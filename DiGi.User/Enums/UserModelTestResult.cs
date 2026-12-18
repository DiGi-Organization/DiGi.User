using System.ComponentModel;

namespace DiGi.User.Enums
{
    /// <summary>
    /// The outcome of the last test of an AI model connected by a user. Stored as a number in <c>user_model.test_result</c>, so values are added, never renumbered.
    /// </summary>
    [Description("User Model Test Result")]
    public enum UserModelTestResult
    {
        /// <summary>
        /// Not tested yet.
        /// </summary>
        [Description("Not tested")] Undefined = 0,

        /// <summary>
        /// The model answers and can use tools.
        /// </summary>
        [Description("Works, can use tools")] Works = 1,

        /// <summary>
        /// The model answers but cannot use tools.
        /// </summary>
        [Description("Answers, but cannot use tools: chat only")] ChatOnly = 2,

        /// <summary>
        /// The assistant's instructions do not fit the model's context.
        /// </summary>
        [Description("The instructions do not fit: raise the model's context length")] ContextTooSmall = 3,

        /// <summary>
        /// The service refused the key.
        /// </summary>
        [Description("The key was refused")] KeyRefused = 4,

        /// <summary>
        /// The model gave no answer.
        /// </summary>
        [Description("No answer")] NoAnswer = 5,
    }
}
