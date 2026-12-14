using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turbopuffer.Exceptions;

namespace Turbopuffer.Models.Namespaces;

/// <summary>
/// The tokenizer to use for full-text search on an attribute. Defaults to `word_v4`
/// for new namespaces.
/// </summary>
[JsonConverter(typeof(TokenizerConverter))]
public enum Tokenizer
{
    /// <summary>
    /// Tokenize text yourself. Only valid on `[]string` attributes, where each string
    /// is one token.
    /// </summary>
    PreTokenizedArray,

    /// <summary>
    /// Like `word_v1`, but discards emoji.
    /// </summary>
    WordV0,

    /// <summary>
    /// Like `word_v2`, but treats ideographic characters as alphanumeric and classifies
    /// characters by Unicode v10.0.
    /// </summary>
    WordV1,

    /// <summary>
    /// Forms tokens from ideographic characters, runs of alphanumeric characters,
    /// and emoji, classified by Unicode v16.0.
    /// </summary>
    WordV2,

    /// <summary>
    /// Splits words using Unicode text segmentation rules (UAX
    /// </summary>
    WordV3,

    /// <summary>
    /// Like `word_v3`, but faster and with fixes for some edge cases. The default
    /// for new namespaces.
    /// </summary>
    WordV4,

    /// <summary>
    /// Splits text on whitespace, keeping punctuation in tokens. Doesn't support
    /// `stemming` or `remove_stopwords`.
    /// </summary>
    Whitespace,

    /// <summary>
    /// Dictionary-based segmentation for Chinese.
    /// </summary>
    Smartcn,

    /// <summary>
    /// Dictionary-based segmentation for Japanese.
    /// </summary>
    Kuromoji,

    /// <summary>
    /// Dictionary-based segmentation for Korean.
    /// </summary>
    Nori,
}

sealed class TokenizerConverter : JsonConverter<Tokenizer>
{
    public override Tokenizer Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "pre_tokenized_array" => Tokenizer.PreTokenizedArray,
            "word_v0" => Tokenizer.WordV0,
            "word_v1" => Tokenizer.WordV1,
            "word_v2" => Tokenizer.WordV2,
            "word_v3" => Tokenizer.WordV3,
            "word_v4" => Tokenizer.WordV4,
            "whitespace" => Tokenizer.Whitespace,
            "smartcn" => Tokenizer.Smartcn,
            "kuromoji" => Tokenizer.Kuromoji,
            "nori" => Tokenizer.Nori,
            _ => (Tokenizer)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Tokenizer value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Tokenizer.PreTokenizedArray => "pre_tokenized_array",
                Tokenizer.WordV0 => "word_v0",
                Tokenizer.WordV1 => "word_v1",
                Tokenizer.WordV2 => "word_v2",
                Tokenizer.WordV3 => "word_v3",
                Tokenizer.WordV4 => "word_v4",
                Tokenizer.Whitespace => "whitespace",
                Tokenizer.Smartcn => "smartcn",
                Tokenizer.Kuromoji => "kuromoji",
                Tokenizer.Nori => "nori",
                _ => throw new TurbopufferInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
