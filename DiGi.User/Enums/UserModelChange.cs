using System.ComponentModel;

namespace DiGi.User.Enums
{
    /// <summary>
    /// The outcome of adding or changing an AI model connected by a user.
    /// </summary>
    [Description("User Model Change")]
    public enum UserModelChange
    {
        /// <summary>
        /// Nothing was attempted, because an argument was missing.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The change was stored.
        /// </summary>
        [Description("Done")] Done = 1,

        /// <summary>
        /// The account, or a connection of this account with that identifier, does not exist.
        /// </summary>
        [Description("Not found")] NotFound = 2,

        /// <summary>
        /// The account already has a connection with that name.
        /// </summary>
        [Description("Name taken")] NameTaken = 3,

        /// <summary>
        /// The account already has the maximum number of connections.
        /// </summary>
        [Description("Limit reached")] LimitReached = 4,

        /// <summary>
        /// The identifier is already in use.
        /// </summary>
        [Description("Identifier taken")] IdentifierTaken = 5,

        /// <summary>
        /// The key was not encrypted with a newer secret than the stored one, so nothing was changed.
        /// </summary>
        [Description("Key version not higher")] KeyVersionNotHigher = 6,
    }
}
