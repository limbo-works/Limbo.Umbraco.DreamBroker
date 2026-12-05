using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json.Linq;
using Skybrud.Essentials.Json.Newtonsoft.Extensions;

namespace Limbo.Umbraco.DreamBroker.Models.Videos;

/// <summary>
/// Class representing the OEmbed value returned by the DreamBroker API.
/// </summary>
public class DreamBrokerOEmbed {

    #region Properties

    /// <summary>
    /// Gets the title of the video.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets the HTML embed code of the video.
    /// </summary>
    public string Html { get; }

    /// <summary>
    /// Gets the thumbnail URL of the video.
    /// </summary>
    public string ThumbnailUrl { get; }

    /// <summary>
    /// Gets the width of the video's thumbnail.
    /// </summary>
    public int ThumbnailWidth { get; }

    /// <summary>
    /// Gets the height of the video's thumbnail.
    /// </summary>
    public int ThumbnailHeight { get; }

    #endregion

    #region Constructors

    private DreamBrokerOEmbed(JObject json) {
        Title = json.GetString("title")!;
        Html = json.GetString("html")!;
        ThumbnailUrl = json.GetString("thumbnail_url")!;
        ThumbnailWidth = json.GetInt32("thumbnail_width");
        ThumbnailHeight = json.GetInt32("thumbnail_height");
    }

    #endregion

    #region Static methods

    [return: NotNullIfNotNull(nameof(json))]
    internal static DreamBrokerOEmbed? Parse(JObject? json) {
        return json == null ? null : new DreamBrokerOEmbed(json);
    }

    #endregion

}