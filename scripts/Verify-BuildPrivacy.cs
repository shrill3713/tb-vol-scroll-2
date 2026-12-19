using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;

if (args.Length != 1)
    throw new ArgumentException("Specify a build directory or portable ZIP.");

try
{
    if (Directory.Exists(args[0]))
    {
        var files = Directory.GetFiles(args[0], "*", SearchOption.AllDirectories);
        if (!files.Any(file => Path.GetFileName(file) == "tb-vol-scroll-2.exe"))
            throw new InvalidDataException("The application executable is missing.");
        foreach (var path in files)
        {
            string name = Path.GetFileName(path);
            var data = File.ReadAllBytes(path);
            if (Path.GetExtension(name).ToLowerInvariant() is ".dll" or ".exe")
                VerifyAssembly(data, name);
            else
            {
                if (name is not ("LICENSE" or "tb-vol-scroll-2.exe.config"))
                    throw new InvalidDataException($"Unexpected build output: {name}.");
                VerifyStrings(data, name);
            }
        }
    }
    else
    {
        using var zip = ZipFile.OpenRead(args[0]);
        if (!zip.Entries.Select(entry => entry.FullName).Order(StringComparer.Ordinal)
                .SequenceEqual(new[] { "LICENSES.txt", "tb-vol-scroll-2.exe" }))
            throw new InvalidDataException("The portable ZIP must contain only the executable and license notices.");

        using var executable = zip.GetEntry("tb-vol-scroll-2.exe")!.Open();
        VerifyAssembly(ReadBytes(executable), "tb-vol-scroll-2.exe");
        using var notices = zip.GetEntry("LICENSES.txt")!.Open();
        VerifyStrings(ReadBytes(notices), "LICENSES.txt");
    }

    Console.WriteLine("Build privacy audit passed.");
    return 0;
}
catch (InvalidDataException error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

static byte[] ReadBytes(Stream input)
{
    using var bytes = new MemoryStream();
    input.CopyTo(bytes);
    return bytes.ToArray();
}

static void VerifyStrings(byte[] data, string name)
{
    // Scan both byte strings and either alignment of UTF-16LE metadata strings.
    const string path = @"(?i)(?<![a-z0-9])(?:[a-z]:[/\\](?!/)|\\\\[a-z0-9][\w.-]*\\|/(?:Users|home|private|tmp|Volumes|build|workspace|__w)/)";
    const string identity = @"(?i)-----BEGIN (?:[A-Z]+ )*(?:PRIVATE KEY|CERTIFICATE)-----|embedded\.mobileprovision|\.provisionprofile";
    var pattern = new Regex($"{path}|{identity}", RegexOptions.CultureInvariant);
    if (pattern.IsMatch(Encoding.Latin1.GetString(data)) ||
        pattern.IsMatch(Encoding.Unicode.GetString(data)) ||
        data.Length > 1 && pattern.IsMatch(Encoding.Unicode.GetString(data.AsSpan(1))))
        throw new InvalidDataException($"Build path or identity material in {name}.");
}

static void VerifyAssembly(byte[] data, string name)
{
    using var pe = new PEReader(new MemoryStream(data));
    var header = pe.PEHeaders.PEHeader ?? throw new InvalidDataException($"Missing PE header in {name}.");
    var cli = pe.PEHeaders.CorHeader ?? throw new InvalidDataException($"Missing CLR header in {name}.");
    if (pe.PEHeaders.CoffHeader.Machine != Machine.I386 ||
        header.Magic != PEMagic.PE32 ||
        (cli.Flags & (CorFlags.ILOnly | CorFlags.Requires32Bit | CorFlags.Prefers32Bit)) != CorFlags.ILOnly)
        throw new InvalidDataException($"Expected IL-only AnyCPU code in {name}.");

    bool application = name == "tb-vol-scroll-2.exe";
    if (header.CertificateTableDirectory.Size != 0 || application && cli.StrongNameSignatureDirectory.Size != 0)
        throw new InvalidDataException($"Unexpected signer identity in {name}.");

    foreach (var entry in pe.ReadDebugDirectory())
    {
        if (entry.Type == DebugDirectoryEntryType.EmbeddedPortablePdb)
            throw new InvalidDataException($"Embedded debug symbols in {name}.");
        if (entry.Type == DebugDirectoryEntryType.CodeView)
        {
            string pdbPath = pe.ReadCodeViewDebugDirectoryData(entry).Path;
            // Framework dependencies can carry public symbol names or mapped source paths.
            if (application || !pdbPath.StartsWith("/_/", StringComparison.Ordinal) &&
                (pdbPath.Contains(':') || pdbPath.Contains('/') || pdbPath.Contains('\\')))
                throw new InvalidDataException($"Build debug information in {name}.");
        }
    }
    VerifyStrings(data, name);

    var metadata = pe.GetMetadataReader();
    var dependencies = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
    if (application && metadata.AssemblyReferences.Any(handle => metadata.GetString(metadata.GetAssemblyReference(handle).Name) == "Costura"))
        throw new InvalidDataException("The application depends on the Costura build-time assembly.");
    foreach (var handle in metadata.ManifestResources)
    {
        var resource = metadata.GetManifestResource(handle);
        string resourceName = metadata.GetString(resource.Name);
        if (!resourceName.StartsWith("costura", StringComparison.Ordinal))
            continue;
        if (!resource.Implementation.IsNil || !resourceName.StartsWith("costura.", StringComparison.Ordinal))
            throw new InvalidDataException($"Unexpected embedded dependency in {name}.");
        var resourceData = pe.GetSectionData(cli.ResourcesDirectory.RelativeVirtualAddress + checked((int)resource.Offset)).GetReader();
        using var contents = new MemoryStream(resourceData.ReadBytes(resourceData.ReadInt32()));
        if (resourceName == "costura.metadata")
        {
            VerifyStrings(contents.ToArray(), resourceName);
            continue;
        }
        bool compressed = resourceName.EndsWith(".compressed", StringComparison.Ordinal);
        string assemblyName = compressed ? resourceName["costura.".Length..^".compressed".Length] : resourceName["costura.".Length..];
        if (!assemblyName.EndsWith(".dll", StringComparison.Ordinal) || !dependencies.Add(assemblyName))
            throw new InvalidDataException($"Unexpected embedded dependency in {name}.");
        if (compressed)
        {
            using var inflate = new DeflateStream(contents, CompressionMode.Decompress);
            VerifyAssembly(ReadBytes(inflate), assemblyName);
        }
        else
        {
            VerifyAssembly(contents.ToArray(), assemblyName);
        }
    }
    if (application && !dependencies.IsSupersetOf(new[] { "audioswitcher.audioapi.coreaudio.dll", "audioswitcher.audioapi.dll", "gma.system.mousekeyhook.dll" }))
        throw new InvalidDataException("Expected embedded audio and mouse hook dependencies.");
    if (application)
        Console.WriteLine($"Verified {dependencies.Count} embedded Windows assemblies.");
}
