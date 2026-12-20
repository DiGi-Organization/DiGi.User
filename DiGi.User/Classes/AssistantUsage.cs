using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.User.Classes
{
    /// <summary>
    /// One account's assistant usage of one kind of model on one day: the totals of that day in the <c>assistant_usage</c> table, in UTC.
    /// <para>Own models and the operator's models are counted in separate rows, so a limit on one kind is not spent by the other. A day with no row counts as zero.</para>
    /// </summary>
    public class AssistantUsage : Core.Classes.SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Day))]
        private readonly DateTimeOffset day;

        [JsonInclude, JsonPropertyName(nameof(OwnModel))]
        private readonly bool ownModel;

        [JsonInclude, JsonPropertyName(nameof(Messages))]
        private readonly long messages;

        [JsonInclude, JsonPropertyName(nameof(Tokens))]
        private readonly long tokens;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantUsage"/> class.
        /// </summary>
        /// <param name="day">The day itself, as midnight UTC.</param>
        /// <param name="ownModel">True for a model the user connected and pays for; false for the operator's models.</param>
        /// <param name="messages">The messages of that day for that kind of model.</param>
        /// <param name="tokens">The tokens of that day for that kind of model.</param>
        public AssistantUsage(DateTimeOffset day, bool ownModel, long messages, long tokens)
            : base()
        {
            this.day = day;
            this.ownModel = ownModel;
            this.messages = messages;
            this.tokens = tokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantUsage"/> class as a copy of another instance.
        /// </summary>
        /// <param name="assistantUsage">The instance to copy, or null for an empty instance.</param>
        public AssistantUsage(AssistantUsage? assistantUsage)
            : base(assistantUsage)
        {
            if (assistantUsage is not null)
            {
                day = assistantUsage.day;
                ownModel = assistantUsage.ownModel;
                messages = assistantUsage.messages;
                tokens = assistantUsage.tokens;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AssistantUsage"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public AssistantUsage(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the day itself, as midnight UTC.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset Day => day;

        /// <summary>
        /// Gets a value indicating whether the counts are for a model the user connected and pays for.
        /// </summary>
        [JsonIgnore]
        public bool OwnModel => ownModel;

        /// <summary>
        /// Gets the messages of that day for that kind of model.
        /// </summary>
        [JsonIgnore]
        public long Messages => messages;

        /// <summary>
        /// Gets the tokens of that day for that kind of model.
        /// </summary>
        [JsonIgnore]
        public long Tokens => tokens;
    }
}
