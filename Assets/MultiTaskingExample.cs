using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class MultiTaskingExample : MonoBehaviour
{
    [SerializeField] private UnityEvent onTaskCompleted;

    private bool isCancelled = false;

    void Start()
    {
        StartCoroutine(RunTaskAsync());
    }

    IEnumerator RunTaskAsync()
    {
        Task task = ExecuteMultiTaskingOperation();

        while (!task.IsCompleted)
        {
            yield return null;
        }

        if (task.IsFaulted && task.Exception != null)
        {
            Debug.LogError($"Task failed: {task.Exception}");
        }
    }

    async Task ExecuteMultiTaskingOperation()
    {
        Debug.Log("Task started...");

        try
        {
            // اجرای تسک‌ها به صورت موازی
            await Task.WhenAll(
                SimulateLongRunningOperation("Task 1", 2000),
                SimulateLongRunningOperation("Task 2", 1500),
                SimulateLongRunningOperation("Task 3", 1000)
            );

            if (!isCancelled)
            {
                Debug.Log("All tasks completed successfully!");

                // فراخوانی UnityEvent در thread اصلی
                // اینجا از Coroutine استفاده می‌کنیم
                StartCoroutine(InvokeUnityEventCoroutine());
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error in task: {ex.Message}");
        }
    }

    IEnumerator InvokeUnityEventCoroutine()
    {
        // منتظر می‌مانیم تا به frame بعد برویم (اطمینان از اجرا در thread اصلی)
        yield return null;

        // حالا می‌توانیم UnityEvent را فراخوانی کنیم
        onTaskCompleted?.Invoke();
    }

    async Task SimulateLongRunningOperation(string taskName, int delayMs)
    {
        Debug.Log($"{taskName} started with delay: {delayMs}ms");

        await Task.Delay(delayMs);

        if (isCancelled)
        {
            Debug.Log($"{taskName} was cancelled");
            return;
        }

        Debug.Log($"{taskName} completed after {delayMs}ms");
    }

    public void CancelTask()
    {
        isCancelled = true;
        Debug.Log("Task cancellation requested");
    }

    // متدهای نمونه برای تست
    public void OnTaskSuccess()
    {
        Debug.Log("UnityEvent invoked successfully! Task completed.");
    }

    public void OnTaskError()
    {
        Debug.Log("Task completed with issues.");
    }
}