using DiGi.User.Enums;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.User.Classes
{
    /// <summary>
    /// The effective value of one assistant setting for one account, and where it comes from: the operator's value for this account, else the one for everybody, else the default - then the stricter of that and the account's own value.
    /// <para>Carries the value stored at each level, the range and the account's own value beside the effective one, so a page or the tray can show the limit, its range and what each level holds without a second read.</para>
    /// </summary>
    public class AssistantSettingResult : Core.Classes.SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Key))]
        private readonly string? key;

        [JsonInclude, JsonPropertyName(nameof(Value))]
        private readonly long value;

        [JsonInclude, JsonPropertyName(nameof(Source))]
        private readonly AssistantSettingSource source;

        [JsonInclude, JsonPropertyName(nameof(Allowed))]
        private readonly long allowed;

        [JsonInclude, JsonPropertyName(nameof(PlatformValue))]
        private readonly long? platformValue;

        [JsonInclude, JsonPropertyName(nameof(AccountValue))]
        private readonly long? accountValue;

        [JsonInclude, JsonPropertyName(nameof(OwnValue))]
        private readonly long? ownValue;

        [JsonInclude, JsonPropertyName(nameof(DefaultValue))]
        private readonly long defaultValue;

        [JsonInclude, JsonPropertyName(nameof(Minimum))]
        private readonly long minimum;

        [JsonInclude, JsonPropertyName(nameof(Maximum))]
        private readonly long maximum;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantSettingResult"/> class.
        /// </summary>
        /// <param name="key">The name of the key.</param>
        /// <param name="value">The effective value: the stricter of <paramref name="allowed"/> and <paramref name="ownValue"/>.</param>
        /// <param name="source">Where the effective value comes from; <see cref="AssistantSettingSource.Undefined"/> when it is the default, and <see cref="AssistantSettingSource.User"/> only when the account's own value is strictly the stricter one.</param>
        /// <param name="allowed">The allowed value: the operator's value for this account, else the one for everybody, else the default.</param>
        /// <param name="platformValue">The value for everybody as it is stored, or null when there is none.</param>
        /// <param name="accountValue">The operator's value for this account as it is stored, or null when there is none.</param>
        /// <param name="ownValue">The account's own stored value, kept as typed, or null when there is none.</param>
        /// <param name="defaultValue">The value that counts when nobody stored one.</param>
        /// <param name="minimum">The smallest value the key accepts.</param>
        /// <param name="maximum">The largest value the key accepts.</param>
        public AssistantSettingResult(string? key, long value, AssistantSettingSource source, long allowed, long? platformValue, long? accountValue, long? ownValue, long defaultValue, long minimum, long maximum)
            : base()
        {
            this.key = key;
            this.value = value;
            this.source = source;
            this.allowed = allowed;
            this.platformValue = platformValue;
            this.accountValue = accountValue;
            this.ownValue = ownValue;
            this.defaultValue = defaultValue;
            this.minimum = minimum;
            this.maximum = maximum;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantSettingResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="assistantSettingResult">The instance to copy, or null for an empty instance.</param>
        public AssistantSettingResult(AssistantSettingResult? assistantSettingResult)
            : base(assistantSettingResult)
        {
            if (assistantSettingResult is not null)
            {
                key = assistantSettingResult.key;
                value = assistantSettingResult.value;
                source = assistantSettingResult.source;
                allowed = assistantSettingResult.allowed;
                platformValue = assistantSettingResult.platformValue;
                accountValue = assistantSettingResult.accountValue;
                ownValue = assistantSettingResult.ownValue;
                defaultValue = assistantSettingResult.defaultValue;
                minimum = assistantSettingResult.minimum;
                maximum = assistantSettingResult.maximum;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantSettingResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public AssistantSettingResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the key.
        /// </summary>
        [JsonIgnore]
        public string? Key => key;

        /// <summary>
        /// Gets the effective value.
        /// </summary>
        [JsonIgnore]
        public long Value => value;

        /// <summary>
        /// Gets where the effective value comes from.
        /// </summary>
        [JsonIgnore]
        public AssistantSettingSource Source => source;

        /// <summary>
        /// Gets the allowed value: the operator's value for this account, else the one for everybody, else the default.
        /// </summary>
        [JsonIgnore]
        public long Allowed => allowed;

        /// <summary>
        /// Gets the value for everybody as it is stored, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public long? PlatformValue => platformValue;

        /// <summary>
        /// Gets the operator's value for this account as it is stored, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public long? AccountValue => accountValue;

        /// <summary>
        /// Gets the account's own stored value, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public long? OwnValue => ownValue;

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
