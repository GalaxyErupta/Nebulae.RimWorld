using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Verse;

namespace Nebulae.RimWorld
{
    /// <summary>
    /// 提供调度任务到主线程的方法
    /// </summary>
    [HarmonyPatch(typeof(Root), nameof(Root.Update))]
    public static class Dispatcher
    {
        /// <summary>
        /// 同步等待主线程执行指定操作
        /// </summary>
        /// <param name="operation">要执行的操作</param>
        public static void Invoke(Action operation)
        {
            if (UnityData.IsInMainThread)
            {
                operation.Invoke();
                return;
            }

            var quest = new ValueQuest(operation);

            ValueQuests.Enqueue(quest);
            quest.Task.GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在主线程执行指定的任务
        /// </summary>
        /// <typeparam name="T">返回值的类型</typeparam>
        /// <param name="operation">要执行的操作</param>
        /// <returns><paramref name="operation"/> 的执行结果。</returns>
        public static T Invoke<T>(Func<T> operation)
        {
            if (UnityData.IsInMainThread)
            {
                return operation.Invoke();
            }

            var taskCompletionSource = new TaskCompletionSource<T>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            Quests.Enqueue(Execute);
            return taskCompletionSource.Task.GetAwaiter().GetResult();

            void Execute()
            {
                try
                {
                    taskCompletionSource.TrySetResult(operation.Invoke());
                }
                catch (Exception e)
                {
                    taskCompletionSource.TrySetException(e);
                }
            }
        }

        /// <summary>
        /// 将指定操作交给主线程执行
        /// </summary>
        /// <param name="operation">要执行的操作</param>
        /// <returns>表示异步操作的 <see cref="ValueTask"/> 对象。</returns>
        public static ValueTask InvokeAsync(Action operation)
        {
            if (UnityData.IsInMainThread)
            {
                operation.Invoke();
                return default;
            }

            var quest = new ValueQuest(operation);

            ValueQuests.Enqueue(quest);

            return quest.ValueTask;
        }

        /// <summary>
        /// 将指定操作交给主线程执行
        /// </summary>
        /// <typeparam name="T">返回值的类型</typeparam>
        /// <param name="operation">要执行的操作</param>
        /// <returns>表示异步操作的 <see cref="ValueTask{T}"/> 对象。</returns>
        public static ValueTask<T> InvokeAsync<T>(Func<T> operation)
        {
            if (UnityData.IsInMainThread)
            {
                return new ValueTask<T>(operation.Invoke());
            }

            var taskCompletionSource = new TaskCompletionSource<T>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            Quests.Enqueue(Execute);
            return new ValueTask<T>(taskCompletionSource.Task);


            void Execute()
            {
                try
                {
                    taskCompletionSource.TrySetResult(operation.Invoke());
                }
                catch (Exception e)
                {
                    taskCompletionSource.TrySetException(e);
                }
            }
        }


        [HarmonyPrefix]
        internal static void Update()
        {
            while (Quests.TryDequeue(out var quest))
            {
                quest.Invoke();
            }

            while (ValueQuests.TryDequeue(out ValueQuest quest))
            {
                quest.Finish();
            }
        }


        //------------------------------------------------------
        //
        //  Internal Static Fields
        //
        //------------------------------------------------------

        #region Internal Static Fields

        private static readonly ConcurrentQueue<Action> Quests = [];

        private static readonly ConcurrentQueue<ValueQuest> ValueQuests = [];

        #endregion


        private readonly struct ValueQuest(Action operation)
        {
            public readonly Action Operation = operation;


            public Task Task => _TaskCompletionSource.Task;

            public ValueTask ValueTask => new(_TaskCompletionSource.Task);


            public void Finish()
            {
                try
                {
                    Operation.Invoke();
                    _TaskCompletionSource.TrySetResult(true);
                }
                catch (Exception e)
                {
                    _TaskCompletionSource.TrySetException(e);
                }
            }


            private readonly TaskCompletionSource<bool> _TaskCompletionSource = new(
                TaskCreationOptions.RunContinuationsAsynchronously);
        }
    }
}
