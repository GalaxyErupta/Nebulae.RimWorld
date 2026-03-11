using Nebulae.RimWorld.WeakEvents;
using System;
using Verse;

namespace Nebulae.RimWorld
{
    /// <summary>
    /// <see cref="NebModSettings{T}.Saved"/> 的事件处理程序
    /// </summary>
    /// <typeparam name="T">Mod 设置类型</typeparam>
    /// <param name="sender">保存的设置</param>
    /// <param name="args">事件数据</param>
    public delegate void SettingsSavedEventHandler<T>(T sender, EventArgs args) where T : NebModSettings<T>;


    /// <summary>
    /// NebulaeFlood's Lib 对 <see cref="ModSettings"/> 的基本实现
    /// </summary>
    public abstract class NebModSettings<T> : ModSettings where T : NebModSettings<T>
    {
        #region Saved
        internal readonly WeakEvent<T, EventArgs> savedEvent = new();

        /// <summary>
        /// 当设置被保存时触发的事件
        /// </summary>
        public event SettingsSavedEventHandler<T> Saved
        {
            add { savedEvent.AddHandler(value); }
            remove { savedEvent.RemoveHandler(value); }
        }
        #endregion


        /// <summary>
        /// 当检查设置内容完整性时调用
        /// </summary>
        public virtual void OnCheckIntegrity() { }
    }
}
