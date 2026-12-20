using System.ComponentModel;

namespace DiGi.User.Enums
{
    /// <summary>
    /// The outcome of writing or resetting an assistant setting value.
    /// </summary>
    [Description("Assistant Setting Change")]
    public enum AssistantSettingChange
    {
        /// <summary>
        /// Nothing was attempted, because an argument was missing or does not belong together: a source that is not one of the three levels, a value for everybody with an account, or a value for one account without it.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The value was stored, or the reset left the level without a value - including when it already had none.
        /// </summary>
        [Description("Done")] Done = 1,

        /// <summary>
        /// The account does not exist, so no value can be stored for it.
        /// </summary>
        [Description("Not found")] NotFound = 2,

        /// <summary>
        /// There is no such key in the list of assistant settings; the value is outside nothing, because the key defines no range.
        /// </summary>
        [Description("Unknown key")] UnknownKey = 3,

        /// <summary>
        /// The value is outside the range of the key. The range itself is in <see cref="Classes.AssistantSettingDefinition"/>, so the caller can name it in the refusal.
        /// </summary>
        [Description("Out of range")] OutOfRange = 4,

        /// <summary>
        /// The account's own value would be looser than the allowed one, so this one is refused rather than stored. An own value may be stricter than the allowed one or equal to it as typed, but never looser.
        /// </summary>
        [Description("Above allowed")] AboveAllowed = 5,
    }
}
