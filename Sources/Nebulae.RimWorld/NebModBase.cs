using Nebulae.RimWorld.UI.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Nebulae.RimWorld
{
    /// <summary>
    /// NebulaeFlood's Lib 对 <see cref="Mod"/> 的基础实现
    /// </summary>
    /// <param name="content">模组内容包</param>
    public abstract class NebModBase(ModContentPack content) : Mod(content)
    {
        static NebModBase()
        {
            Nebulae.Harmony.PatchAll(Assembly.GetExecutingAssembly());
        }


        /// <summary>
        /// 获取当前 Mod 的设置窗口
        /// </summary>
        /// <returns>当前 Mod 的设置窗口。</returns>
        protected internal abstract ModSettingWindow GetSettingWindow();

        /// <summary>
        /// 获取当前 Mod 的设置选项名
        /// </summary>
        /// <returns>当前 Mod 的设置选项名。</returns>
        public override string SettingsCategory() => Content.Name;
    }
}
