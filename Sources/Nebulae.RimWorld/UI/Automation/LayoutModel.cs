using Nebulae.RimWorld.UI.Automation.Attributes;
using Nebulae.RimWorld.UI.Core.Data.Utilities;
using Nebulae.RimWorld.UI.Utilities;
using System.Reflection;
using System.Text;
using Verse;

namespace Nebulae.RimWorld.UI.Automation
{
    internal readonly struct LayoutModel
    {
        public readonly LayoutEntryBaseAttribute Info;
        public readonly LayoutEntryType EntryType;

        public readonly string Label;
        public readonly string Name;
        public readonly string Tooltip;

        public readonly object Owner;
        private readonly MemberInfo _member;


        internal LayoutModel(StringBuilder keyBuilder, string translationKeyPrefix, LayoutEntryBaseAttribute info, MemberInfo member, object owner)
        {
            Info = info;
            EntryType = info.EntryType;
            _member = member;
            Name = member.Name;
            Owner = owner;

            string key = info.GetLabel(member);
            Label = keyBuilder.Append(translationKeyPrefix).Append('.').Append(key).Append(".Label").ToString().Translate().ResolveSafe() ?? string.Empty;

            if (info.Prompted)
            {
                keyBuilder.Remove(keyBuilder.Length - 6, 6);
                keyBuilder.Append(".Tooltip");

                Tooltip = keyBuilder.ToString().Translate().ResolveSafe() ?? string.Empty;
            }
            else
            {
                Tooltip = string.Empty;
            }

            keyBuilder.Clear();
        }

        public T? GetValue<T>() => _member.GetValue<T>(Owner);
    }
}
