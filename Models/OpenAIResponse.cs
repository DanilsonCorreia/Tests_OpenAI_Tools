using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TestsTools.Models
{
    public class OpenAIResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("object")]
        public string Object { get; set; }

        [JsonProperty("created_at")]
        public long CreatedAt { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("error")]
        public object Error { get; set; }

        [JsonProperty("incomplete_details")]
        public object IncompleteDetails { get; set; }

        [JsonProperty("instructions")]
        public object Instructions { get; set; }

        [JsonProperty("max_output_tokens")]
        public object MaxOutputTokens { get; set; }

        [JsonProperty("model")]
        public string Model { get; set; }

        [JsonProperty("output")]
        public List<Output> Output { get; set; }

        [JsonProperty("parallel_tool_calls")]
        public bool ParallelToolCalls { get; set; }

        [JsonProperty("previous_response_id")]
        public object PreviousResponseId { get; set; }

        [JsonProperty("reasoning")]
        public Reasoning Reasoning { get; set; }

        [JsonProperty("store")]
        public bool Store { get; set; }

        [JsonProperty("temperature")]
        public double Temperature { get; set; }

        [JsonProperty("text")]
        public TextConfig Text { get; set; }

        [JsonProperty("tool_choice")]
        public string ToolChoice { get; set; }

        [JsonProperty("tools")]
        public List<Tool> Tools { get; set; }

        [JsonProperty("top_p")]
        public double TopP { get; set; }

        [JsonProperty("truncation")]
        public string Truncation { get; set; }

        [JsonProperty("usage")]
        public Usage Usage { get; set; }

        [JsonProperty("user")]
        public object User { get; set; }

        [JsonProperty("metadata")]
        public Dictionary<string, object> Metadata { get; set; }
    }

    public class Output
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        // Campos usados apenas em "message"
        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("content")]
        public List<Content> Content { get; set; }

        // Campos usados apenas em "function_call"
        [JsonProperty("call_id")]
        public string CallId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("arguments")]
        public string Arguments { get; set; }
    }

    public class Content
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("annotations")]
        public List<object> Annotations { get; set; }

        [JsonProperty("logprobs")]
        public List<object> Logprobs { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }
    }

    public class Reasoning
    {
        [JsonProperty("effort")]
        public object Effort { get; set; }

        [JsonProperty("summary")]
        public object Summary { get; set; }
    }

    public class TextConfig
    {
        [JsonProperty("format")]
        public TextFormat Format { get; set; }

        [JsonProperty("verbosity")]
        public string Verbosity { get; set; }
    }

    public class TextFormat
    {
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    public class Tool
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("parameters")]
        public ToolParameters Parameters { get; set; }

        [JsonProperty("strict")]
        public bool Strict { get; set; }
    }

    public class ToolParameters
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("properties")]
        public Dictionary<string, ToolProperty> Properties { get; set; }

        [JsonProperty("required")]
        public List<string> Required { get; set; }

        [JsonProperty("additionalProperties")]
        public bool? AdditionalProperties { get; set; }
    }

    public class ToolProperty
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("enum")]
        public List<string> Enum { get; set; }
    }

    public class Usage
    {
        [JsonProperty("input_tokens")]
        public int InputTokens { get; set; }

        [JsonProperty("output_tokens")]
        public int OutputTokens { get; set; }

        [JsonProperty("output_tokens_details")]
        public InputTokensDetails OutputTokensDetails { get; set; }
        [JsonProperty("input_tokens_details")]
        public OutputTokensDetails InputTokensDetails { get; set; }

        [JsonProperty("total_tokens")]
        public int TotalTokens { get; set; }
    }

    public class OutputTokensDetails
    {
        [JsonProperty("reasoning_tokens")]
        public int ReasoningTokens { get; set; }
    }
    public class InputTokensDetails
    {
        [JsonProperty("cached_tokens")]
        public int ReasoningTokens { get; set; }
    }
}
