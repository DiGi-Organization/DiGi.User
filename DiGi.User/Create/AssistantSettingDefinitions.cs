using DiGi.User.Classes;
using System.Collections.Generic;

namespace DiGi.User
{
    /// <summary>
    /// Provides static factory methods for the objects of the DiGi user system.
    /// </summary>
    public static partial class Create
    {
        /// <summary>
        /// Creates the list of assistant setting keys with their defaults and ranges. The list is code, not data: a new installation behaves exactly as the documents describe, keys are added, never renamed, and no stored row is needed for a limit to have its agreed value.
        /// <para>The five keys are the assistant limits (24 §2.4): <c>assistant.messagesPerHour</c> (60, 1-500), <c>assistant.messagesPerDay</c> and <c>assistant.tokensPerDay</c> (both 0 until the operator sets them, 0-5,000 and 0-100,000,000), <c>assistant.ownMessagesPerDay</c> (200, 0-5,000) and <c>assistant.maxOwnModels</c> (10, 1-50). Every call returns a fresh list, so a caller may keep or change what it gets without the next caller noticing.</para>
        /// </summary>
        /// <returns>The list of the assistant setting keys, in the order the documents list them.</returns>
        public static List<AssistantSettingDefinition> AssistantSettingDefinitions()
        {
            return
            [
                new AssistantSettingDefinition("assistant.messagesPerHour", 60, 1, 500),
                new AssistantSettingDefinition("assistant.messagesPerDay", 0, 0, 5000),
                new AssistantSettingDefinition("assistant.tokensPerDay", 0, 0, 100000000),
                new AssistantSettingDefinition("assistant.ownMessagesPerDay", 200, 0, 5000),
                new AssistantSettingDefinition("assistant.maxOwnModels", 10, 1, 50),
            ];
        }
    }
}
