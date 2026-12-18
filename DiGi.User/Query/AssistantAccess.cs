namespace DiGi.User
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves a stored assistant access value, denying by default: a missing, undefined or unknown value is <see cref="Enums.AssistantAccess.Off"/>.
        /// </summary>
        /// <param name="value">The stored value, or null when there is none.</param>
        /// <returns><see cref="Enums.AssistantAccess.Off"/>, <see cref="Enums.AssistantAccess.OwnModels"/> or <see cref="Enums.AssistantAccess.AllModels"/>.</returns>
        public static Enums.AssistantAccess AssistantAccess(this int? value)
        {
            return value switch
            {
                (int)Enums.AssistantAccess.OwnModels => Enums.AssistantAccess.OwnModels,
                (int)Enums.AssistantAccess.AllModels => Enums.AssistantAccess.AllModels,
                _ => Enums.AssistantAccess.Off,
            };
        }
    }
}
