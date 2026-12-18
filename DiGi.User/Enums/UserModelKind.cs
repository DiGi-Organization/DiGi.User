using System.ComponentModel;

namespace DiGi.User.Enums
{
    /// <summary>
    /// Where an AI model connected by a user runs. Stored as a number in <c>user_model.kind</c>, so values are added, never renumbered.
    /// </summary>
    [Description("User Model Kind")]
    public enum UserModelKind
    {
        /// <summary>
        /// Not set.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A cloud service, called with the user's own key.
        /// </summary>
        [Description("Cloud service")] Cloud = 1,

        /// <summary>
        /// A model program on the user's own computer, reached through DiGi Node.
        /// </summary>
        [Description("My computer")] OwnComputer = 2,
    }
}
