using System.ComponentModel;

namespace DiGi.User.Enums
{
    /// <summary>
    /// Which AI models the DiGi assistants may answer an account with. Stored as a number in <c>users.assistant_access</c>, so values are added, never renumbered.
    /// </summary>
    [Description("Assistant Access")]
    public enum AssistantAccess
    {
        /// <summary>
        /// No readable value; treated as <see cref="Off"/>.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The account has no assistant. The value of every new account.
        /// </summary>
        [Description("Off")] Off = 1,

        /// <summary>
        /// Only models the user connected and pays for (<see cref="Classes.UserModel"/>).
        /// </summary>
        [Description("Own models only")] OwnModels = 2,

        /// <summary>
        /// Also the models the operator pays for.
        /// </summary>
        [Description("DiGi and own models")] AllModels = 3,
    }
}
