using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace StormDreams.Toolkit.Utilities
{
    /// <summary>
    /// A high-performance, colored custom logging utility for Unity.
    /// Automatically tracks calling classes. Info, Success and Custom calls are stripped from release builds;
    /// Warning and Error are always kept.
    /// </summary>
    public static class SDLogger
    {
        // Default Hex Color Palette
        private const string INFO_COLOR = "#3498db"; // Blue
        private const string SUCCESS_COLOR = "#2ecc71"; // Green
        private const string WARNING_COLOR = "#f1c40f"; // Yellow
        private const string ERROR_COLOR = "#e74c3c"; // Red
        private const string CATEGORY_COLOR = "#95a5a6"; // Slate Gray
        private const string UNKNOWN_CLASS_NAME = "Unknown";

        // Caller file paths are compile-time constants, so each file's class name is computed only once.
        // Concurrent because Debug.Log may be called from background threads.
        private static readonly ConcurrentDictionary<string, string> _classNames = new();

        /// <summary>
        /// Logs a standard informational message or object.
        /// </summary>
        /// <param name="message">The object or message to log.</param>
        /// <param name="filePath">Automatically injected path of the calling file to extract the class name.</param>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [HideInCallstack]
        public static void Info(object message, [CallerFilePath] string filePath = "") => Write(LogType.Log, message, INFO_COLOR, filePath);

        /// <summary>
        /// Logs a success state message or object.
        /// </summary>
        /// <param name="message">The object or message to log.</param>
        /// <param name="filePath">Automatically injected path of the calling file to extract the class name.</param>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [HideInCallstack]
        public static void Success(object message, [CallerFilePath] string filePath = "") =>
            Write(LogType.Log, message, SUCCESS_COLOR, filePath);

        /// <summary>
        /// Logs a warning message or object through Unity's native warning channel.
        /// Kept in all builds, including release.
        /// </summary>
        /// <param name="message">The object or warning message to log.</param>
        /// <param name="filePath">Automatically injected path of the calling file to extract the class name.</param>
        [HideInCallstack]
        public static void Warning(object message, [CallerFilePath] string filePath = "") =>
            Write(LogType.Warning, message, WARNING_COLOR, filePath);

        /// <summary>
        /// Logs an error message or object through Unity's native error channel.
        /// Kept in all builds, including release.
        /// </summary>
        /// <param name="message">The object or error message to log.</param>
        /// <param name="filePath">Automatically injected path of the calling file to extract the class name.</param>
        [HideInCallstack]
        public static void Error(object message, [CallerFilePath] string filePath = "") =>
            Write(LogType.Error, message, ERROR_COLOR, filePath);

        /// <summary>
        /// Logs an exception through Unity's native exception channel, keeping its full stack trace.
        /// Kept in all builds, including release.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="context">Optional object to highlight in the Hierarchy when the log is clicked.</param>
        [HideInCallstack]
        public static void Exception(System.Exception exception, Object context = null)
        {
            if (exception == null)
            {
                Write(LogType.Error, "Exception was null.", ERROR_COLOR, string.Empty);
                return;
            }

            UnityEngine.Debug.unityLogger.LogException(exception, context);
        }

        /// <summary>
        /// Logs a message or object with a custom hex color code.
        /// </summary>
        /// <param name="message">The object or message to log.</param>
        /// <param name="colorHex">The hex color code for the text formatting (e.g., "#FF00FF").</param>
        /// <param name="filePath">Automatically injected path of the calling file to extract the class name.</param>
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [HideInCallstack]
        public static void Custom(object message, string colorHex, [CallerFilePath] string filePath = "") =>
            Write(LogType.Log, message, colorHex, filePath);

        [HideInCallstack]
        private static void Write(LogType logType, object message, string colorHex, string filePath)
        {
            string className = GetClassName(filePath);
            string messageStr = message?.ToString() ?? "null";

            UnityEngine.Debug.unityLogger.Log(
                logType,
                (object)$"<color={CATEGORY_COLOR}>[{className}]</color> <color={colorHex}>{messageStr}</color>");
        }

        private static string GetClassName(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return UNKNOWN_CLASS_NAME;
            }

            return _classNames.GetOrAdd(filePath, Path.GetFileNameWithoutExtension);
        }
    }
}
