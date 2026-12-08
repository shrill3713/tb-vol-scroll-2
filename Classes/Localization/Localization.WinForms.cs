using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace tb_vol_scroll.Classes
{
    internal static partial class Localization
    {
        private static readonly ConditionalWeakTable<Control, Action> bindings =
            new ConditionalWeakTable<Control, Action>();
        private static readonly List<WeakReference> owners = new List<WeakReference>();

        // Modal dialogs in the original app are not always disposed by callers.
        // Weak ownership prevents the language registry from keeping them alive.
        public static void Register(Control owner, Action apply)
        {
            bindings.Remove(owner);
            bindings.Add(owner, apply);
            owners.RemoveAll(reference => !reference.IsAlive || reference.Target == owner);
            owners.Add(new WeakReference(owner));
            apply();
        }

        static partial void RefreshControls()
        {
            owners.RemoveAll(reference =>
            {
                var owner = reference.Target as Control;
                return owner == null || owner.IsDisposed;
            });
            foreach (WeakReference reference in owners.ToArray())
            {
                var owner = reference.Target as Control;
                Action apply;
                if (owner != null && !owner.IsDisposed && bindings.TryGetValue(owner, out apply)) apply();
            }
        }

        public static void PrepareDialog(Form form)
        {
            // The original fixed layouts have little room for translated labels.
            // Widen positions and controls together without changing font sizes.
            float available = Math.Max(form.Width, Screen.FromControl(form).WorkingArea.Width - 24);
            float factor = Math.Min(1.35f, available / form.Width);
            form.Scale(new SizeF(factor, 1));
        }
    }
}
