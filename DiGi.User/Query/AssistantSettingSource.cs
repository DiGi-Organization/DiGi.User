namespace DiGi.User
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves a stored assistant setting source value, denying by default: a missing, undefined or unknown value is <see cref="Enums.AssistantSettingSource.Undefined"/> and counts as no value at that level.
        /// </summary>
        /// <param name="value">The stored value, or null when there is none.</param>
        /// <returns><see cref="Enums.AssistantSettingSource.Platform"/>, <see cref="Enums.AssistantSettingSource.Account"/>, <see cref="Enums.AssistantSettingSource.User"/>, or <see cref="Enums.AssistantSettingSource.Undefined"/>.</returns>
        public static Enums.AssistantSettingSource AssistantSettingSource(this int? value)
        {
            return value switch
            {
                (int)Enums.AssistantSettingSource.Platform => Enums.AssistantSettingSource.Platform,
                (int)Enums.AssistantSettingSource.Account => Enums.AssistantSettingSource.Account,
                (int)Enums.AssistantSettingSource.User => Enums.AssistantSettingSource.User,
                _ => Enums.AssistantSettingSource.Undefined,
            };
        }
    }
}
