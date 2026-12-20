using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.User.Classes
{
    /// <summary>
    /// One key of the assistant settings list: its name, its default and the range the value may take.
    /// <para>The list itself is code, not data (<see cref="DiGi.User.Create.AssistantSettingDefinitions"/>), so a new installation behaves exactly as the documents describe and a page can name the range in a refusal. No stored row means the default counts.</para>
    /// </summary>
    public class AssistantSettingDefinition : Core.Classes.SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(DefaultValue))]
        private readonly long defaultValue;

        [JsonInclude, JsonPropertyName(nameof(Minimum))]
        private readonly long minimum;

        [JsonInclude, JsonPropertyName(nameof(Maximum))]
        private readonly long maximum;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantSettingDefinition"/> class.
        /// </summary>
        /// <param name="key">The name of the key, from the list in code. Keys are added, never renamed.</param>
        /// <param name="defaultValue">The value that counts when nobody stored one.</param>
        /// <param name="minimum">The smallest value the key accepts.</param>
        /// <param name="maximum">The largest value the key accepts.</param>
        public AssistantSettingDefinition(string? key, long defaultValue, long minimum, long maximum)
            : base()
        {
            this.key = key;
            this.defaultValue = defaultValue;
            this.minimum = minimum;
            this.maximum = maximum;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantSettingDefinition"/> class as a copy of another instance.
        /// </summary>
        /// <param name="assistantSettingDefinition">The instance to copy, or null for an empty instance.</param>
        public AssistantSettingDefinition(AssistantSettingDefinition? assistantSettingDefinition)
            : base(assistantSettingDefinition)
        {
            if (assistantSettingDefinition is not null)
            {
                key = assistantSettingDefinition.key;
                defaultValue = assistantSettingDefinition.defaultValue;
                minimum = assistantSettingDefinition.minimum;
                maximum = assistantSettingDefinition.maximum;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantSettingDefinition"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public AssistantSettingDefinition(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the key.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the value that counts when nobody stored one.
        /// </summary>
        [JsonIgnore]
        public long DefaultValue => defaultValue;

        /// <summary>
        /// Gets the smallest value the key accepts.
        /// </summary>
        [JsonIgnore]
        public long Minimum => minimum;

        /// <summary>
        /// Gets the largest value the key accepts.
        /// </summary>
        [JsonIgnore]
        public long Maximum => maximum;
    }
}
