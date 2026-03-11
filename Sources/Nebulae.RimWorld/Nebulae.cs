using HarmonyLib;
using Nebulae.RimWorld.Collections;
using Nebulae.RimWorld.Diagnostics;
using Nebulae.RimWorld.UI.Controls;
using Nebulae.RimWorld.UI.Controls.Converters;
using Nebulae.RimWorld.UI.Core.Data.Bindings;
using Nebulae.RimWorld.WeakEvents;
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
    /// 提供 NebulaeFlood's Lib 的全局信息和共享服务
    /// </summary>
    public static class Nebulae
    {
        /// <summary>
        /// 作为标识的字符串
        /// </summary>
        public const string Identity = "NebulaeFlood's Lib";


        /// <summary>
        /// NebulaeFlood's Lib 使用的 <see cref="HarmonyLib.Harmony"/> 实例
        /// </summary>
        public static readonly Harmony Harmony = new(Identity);


        /// <summary>
        /// 初始化器
        /// </summary>
        public static class Initializer
        {
            /// <summary>
            /// 获取一个值，该值指示初始化阶段是否还未开始
            /// </summary>
            public static bool IsInitial => _quests is not null;


            /// <summary>
            /// 注册一个初始化任务
            /// </summary>
            /// <param name="quest">表示任务的委托</param>
            /// <param name="questName">任务名称</param>
            /// <param name="source">任务来源</param>
            public static void Register(Action quest, string questName, ModContentPack source)
            {
                ThrowHelpers.ThrowIfArgumentNull(quest);

                if (_quests is null)
                {
                    Identity.Error(
                        "Cannot register any initialization quest after the initialization phase has ended.");
                }
                else
                {
                    _quests.Add(new Quest(quest, questName, source.Name));
                }
            }


            internal static void Initialize()
            {
                if (_quests is null)
                {
                    return;
                }

                LoadDefaultConverters();

                Span<Quest> quests = _quests.AsSpan();

                for (int i = 0; i < quests.Length; i++)
                {
                    quests[i].Finish();
                }

                _quests = null;
            }


            //------------------------------------------------------
            //
            //  Log Helpers
            //
            //------------------------------------------------------

            #region Log Helpers

            private static string BuildLogMessage(bool isFailed, string title, string questName, string additionalInfo)
            {
                string color = isFailed ? "orange" : "cyan";
                string questPart = string.IsNullOrEmpty(questName)
                    ? $"from <color={color}><{title}></color>"
                    : $"named <color={color}><{title}>[{questName}]</color>";

                string status = isFailed ? "occurred an exception." : "finished.";
                return $"A start up quest {questPart} {status}\n---> {additionalInfo}";
            }

            private static void LoadDefaultConverters()
            {
                try
                {
                    BindingBase.AddDefaultConverter(typeof(ToggleState), typeof(bool), ToggleStateToBoolean.Instance);
                    BindingBase.AddDefaultConverter(typeof(ToggleState), typeof(Visibility), ToggleStateToVisibility.Instance);
                    LogQuestFinished(Identity, "Load Default Converters", MethodBase.GetCurrentMethod()!);
                }
                catch (Exception e)
                {
                    LogQuestFailed(Identity, "Load Default Converters", e);
                }
            }

            private static void LogQuestFailed(string modName, string questName, Exception e)
            {
                string message = BuildLogMessage(isFailed: true, modName, questName, additionalInfo: e.ToString());
                Identity.Error(message);
            }

            private static void LogQuestFinished(string modName, string questName, MethodBase method)
            {
                string additionalInfo = $"{method.DeclaringType}.{method.Name}.";
                string message = BuildLogMessage(isFailed: false, modName, questName, additionalInfo);
                Identity.Succeed(message);
            }

            #endregion


            private static Collector<Quest>.Box? _quests = [];


            private readonly struct Quest(Action action, string name, string mod)
            {
                //------------------------------------------------------
                //
                //  Public Fields
                //
                //------------------------------------------------------

                #region Public Fields

                public readonly Action Action = action;
                public readonly string Mod = mod;
                public readonly string Name = name;

                #endregion


                public void Finish()
                {
                    try
                    {
                        Action.Invoke();
                        LogQuestFinished(Mod, Name, Action.Method);
                    }
                    catch (Exception e)
                    {
                        LogQuestFailed(Mod, Name, e);
                    }
                }
            }
        }


        /// <summary>
        /// UI 相关功能
        /// </summary>
        public static class UI
        {
            /// <summary>
            /// <see cref="ScaleChanged"/> 的事件处理程序
            /// </summary>
            /// <param name="sender">发起事件的 <see cref="Harmony"/></param>
            /// <param name="args">事件数据</param>
            public delegate void ScaleChangedEventHandler(Harmony sender, ScaleChangedEventArgs args);


            #region ScaleChanged
            internal static readonly WeakEvent<Harmony, ScaleChangedEventArgs> ScaleChangedEvent = new();

            /// <summary>
            /// UI 缩放比例改变时发生
            /// </summary>
            public static event ScaleChangedEventHandler ScaleChanged
            {
                add { ScaleChangedEvent.AddHandlerUnsafe(value); }
                remove { ScaleChangedEvent.RemoveHandler(value); }
            }
            #endregion


            /// <summary>
            /// <see cref="ScaleChanged"/> 的事件数据
            /// </summary>
            /// <param name="newScale">新的 UI 缩放比例</param>
            public sealed class ScaleChangedEventArgs(float newScale) : EventArgs
            {
                /// <summary>
                /// 新的 UI 缩放比例
                /// </summary>
                public readonly float NewScale = newScale;
            }
        }
    }
}
