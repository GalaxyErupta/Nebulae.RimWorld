using Nebulae.RimWorld.UI.Controls.Basic;
using Nebulae.RimWorld.UI.Windows;
using System;
using System.Diagnostics.CodeAnalysis;
using Verse;

namespace Nebulae.RimWorld
{
    /// <summary>
    /// NebulaeFlood's Lib 可修改设置窗口的对 <see cref="Mod"/> 的实现
    /// </summary>
    /// <typeparam name="T">Mod 设置类型</typeparam>
    public abstract class NebMod<T> : NebModBase where T : NebModSettings<T>, new()
    {
        //------------------------------------------------------
        //
        //  Public Static Properties
        //
        //------------------------------------------------------

        #region Public Static Properties

        /// <summary>
        /// 获取当前 Mod 的内容
        /// </summary>
        public static ModContentPack ContentPack => _mod.Content;

        /// <summary>
        /// 获取当前 Mod 的设置内容
        /// </summary>
        public static T Settings => _settings;

        /// <summary>
        /// 获取当前 Mod 的 <see cref="System.Type"/>
        /// </summary>
        public static Type Type => _type;

        /// <summary>
        /// 获取当前 Mod 的设置窗口
        /// </summary>
        public static ModSettingWindow Window => _settingWindow;

        #endregion


        /// <summary>
        /// 为 <see cref="NebMod{T}"/> 及其派生类实现基本初始化
        /// </summary>
        /// <param name="content">Mod 内容</param>
        protected NebMod(ModContentPack content) : base(content)
        {
            _mod = this;
            _settings = GetSettings<T>();
            _type = GetType();

            if (_settings is null)
            {
                return;
            }

            _settings.OnCheckIntegrity();

            Nebulae.Initializer.Register(Initialize, $"Initialize Setting Window", content);
        }


        /// <summary>
        /// 初始化设置窗口
        /// </summary>
        public static void ResetSettingWindow()
        {
            _settingWindow.Content = _mod.CreateContent();
        }


        /// <summary>
        /// 保存设置内容
        /// </summary>
        public override void WriteSettings()
        {
            base.WriteSettings();
            _settings.savedEvent.Invoke(_settings, EventArgs.Empty);
        }


        /// <inheritdoc/>
        protected internal override sealed ModSettingWindow GetSettingWindow() => _settingWindow;


        //------------------------------------------------------
        //
        //  Protected Methods
        //
        //------------------------------------------------------

        #region Protected Methods

        /// <summary>
        /// 创建 Mod 设置窗口的内容
        /// </summary>
        /// <returns>Mod 设置窗口的内容</returns>
        protected abstract Control CreateContent();

        /// <summary>
        /// Mod 设置窗口创建后执行的方法
        /// </summary>
        protected virtual void OnInitialized() { }

        /// <summary>
        /// Mod 设置窗口即将创建时执行的方法
        /// </summary>
        protected virtual void OnInitializing() { }

        #endregion


        private void Initialize()
        {
            OnInitializing();

            _settingWindow = new ModSettingWindow(this)
            {
                Content = CreateContent()
            };

            OnInitialized();
        }


        //------------------------------------------------------
        //
        //  Private Static Fields
        //
        //------------------------------------------------------

        #region Private Static Fields

        [AllowNull]
        private static NebMod<T> _mod;
        [AllowNull]
        private static T _settings;
        [AllowNull]
        private static ModSettingWindow _settingWindow;
        [AllowNull]
        private static Type _type;

        #endregion
    }
}
