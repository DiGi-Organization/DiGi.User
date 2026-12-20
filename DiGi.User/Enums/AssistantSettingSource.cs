using System.ComponentModel;

namespace DiGi.User.Enums
{
    /// <summary>
    /// Who an assistant setting value is for: the value for everybody, the Superuser's value for one account, or the account's own value. Stored as a number in <c>assistant_setting.source</c>, so values are added, never renumbered; <c>Organization = 4</c> arrives with the organizations track.
    /// </summary>
    [Description("Assistant Setting Source")]
    public enum AssistantSettingSource
    {
        /// <summary>
        /// No readable value. Never stored: a stored value nobody knows reads as this and counts as no value at that level.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The value for everybody, set by the operator (<c>Platform</c>, <c>user_id</c> NULL).
        /// </summary>
        [Description("Platform")] Platform = 1,

        /// <summary>
        /// The operator's value for one account (<c>Account</c>), which stands in place of the value for everybody.
        /// </summary>
        [Description("Account")] Account = 2,

        /// <summary>
        /// The account's own value (<c>User</c>), kept as typed and never looser than the allowed one: a stricter value counts over it, an equal one changes nothing, and a looser one is refused.
        /// </summary>
        [Description("User")] User = 3,
    }
}
