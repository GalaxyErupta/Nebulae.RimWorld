using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace Nebulae.RimWorld.Diagnostics
{
    /// <summary>
    /// 日志写入的工具类
    /// </summary>
    public static class LogHelpers
    {
        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交错误
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">错误内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Error(this string subject, string message, string color = "3F48CCFF")
        {
            Log.Error($"<color=#{color}>[{subject}]</color> {message}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交错误
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">错误内容</param>
        /// <param name="additionalContent">附加内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Error(this string subject, string message, object additionalContent, string color = "3F48CCFF")
        {
            Log.Error($"<color=#{color}>[{subject}]</color> {message}--->\n {additionalContent.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}--->\n {additionalContent.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交错误
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="content">错误内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Error(this string subject, object content, string color = "3F48CCFF")
        {
            Log.Error($"<color=#{color}>[{subject}]</color> {content.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {content.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交错误
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="content">错误内容</param>
        /// <param name="additionalContent">附加内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Error(this string subject, object content, object additionalContent, string color = "3F48CCFF")
        {
            Log.Error($"<color=#{color}>[{subject}]</color> {content.AsLog()}--->\n {additionalContent.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {content.AsLog()}--->\n {additionalContent.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交日志
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">日志内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Message(this string subject, string message, string color = "3F48CCFF")
        {
            Log.Message($"<color=#{color}>[{subject}]</color> {message}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交日志
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">日志内容</param>
        /// <param name="additionalContent">附加内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Message(this string subject, string message, object additionalContent, string color = "3F48CCFF")
        {
            Log.Message($"<color=#{color}>[{subject}]</color> {message}--->\n {additionalContent.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}--->\n {additionalContent.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交日志
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="content">日志内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Message(this string subject, object content, string color = "3F48CCFF")
        {
            Log.Message($"<color=#{color}>[{subject}]</color> {content.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {content.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交日志
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="content">日志内容</param>
        /// <param name="additionalContent">附加内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Message(this string subject, object content, object additionalContent, string color = "3F48CCFF")
        {
            Log.Message($"<color=#{color}>[{subject}]</color> {content.AsLog()}--->\n {additionalContent.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {content.AsLog()}--->\n {additionalContent.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交成功信息
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">日志内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Succeed(this string subject, string message, string color = "3F48CCFF")
        {
            Log.Message($"<color=#{color}>[{subject}]</color> <color=lime>{message}</color>");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交成功信息
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">日志内容</param>
        /// <param name="additionalContent">附加内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Success(this string subject, string message, object additionalContent, string color = "3F48CCFF")
        {
            Log.Message($"<color=#{color}>[{subject}]</color> <color=lime>{message}</color>--->\n {additionalContent.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}--->\n {additionalContent.AsLog()}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="logLabel"/> 为主语，提交 Harmony 转译信息
        /// </summary>
        /// <param name="logLabel">主语</param>
        /// <param name="succeeded">是否转译成功</param>
        /// <param name="type">方法被转译的类</param>
        /// <param name="methodName">转译方法的名称</param>
        /// <param name="color"><paramref name="logLabel"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        public static void Transpiler(this string logLabel, bool succeeded, Type type, string methodName, string color = "3F48CCFF")
        {
            if (succeeded)
            {
                logLabel.Succeed($"Succeeded to transpile method.\n---> <color=cyan>{type.FullName}.{methodName}</color>", color);
            }
            else
            {
                logLabel.Error($"Failed to transpile method.\n---> <color=cyan>{type.FullName}.{methodName}</color>", color);
            }
        }

        /// <summary>
        /// 以 <paramref name="logLabel"/> 为主语，提交 Harmony 转译信息
        /// </summary>
        /// <param name="logLabel">主语</param>
        /// <param name="succeeded">是否转译成功</param>
        /// <param name="typeFullName">方法被转译的类的全名</param>
        /// <param name="methodName">转译方法的名称</param>
        /// <param name="color"><paramref name="logLabel"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        public static void Transpiler(this string logLabel, bool succeeded, string typeFullName, string methodName, string color = "3F48CCFF")
        {
            if (succeeded)
            {
                logLabel.Succeed($"Succeeded to transpile method.\n---> <color=cyan>{typeFullName}.{methodName}</color>", color);
            }
            else
            {
                logLabel.Error($"Failed to transpile method.\n---> <color=cyan>{typeFullName}.{methodName}</color>", color);
            }
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交警告
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">警告内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Warning(this string subject, string message, string color = "3F48CCFF")
        {
            Log.Warning($"<color=#{color}>[{subject}]</color> {message}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}");
#endif
        }

        /// <summary>
        /// 以 <paramref name="subject"/> 为主语，提交警告
        /// </summary>
        /// <param name="subject">主语</param>
        /// <param name="message">警告内容</param>
        /// <param name="additionalContent">附加内容</param>
        /// <param name="color"><paramref name="subject"/> 要设置的颜色。格式详见 Unity 富文本。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Warning(this string subject, string message, object additionalContent, string color = "3F48CCFF")
        {
            Log.Warning($"<color=#{color}>[{subject}]</color> {message}--->\n {additionalContent.AsLog()}");
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"[{subject}] {message}--->\n {additionalContent.AsLog()}");
#endif
        }
    }
}
