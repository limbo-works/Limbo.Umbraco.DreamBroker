using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Limbo.Umbraco.DreamBroker.Exceptions;
using Limbo.Umbraco.DreamBroker.Models.Channels;
using Limbo.Umbraco.DreamBroker.Models.Videos;
using Limbo.Umbraco.DreamBroker.Models.Videos.Intermediary;
using Newtonsoft.Json;
using Skybrud.Essentials.Http;
using Skybrud.Essentials.Http.Collections;
using Skybrud.Essentials.Json.Newtonsoft;
using Skybrud.Essentials.Json.Newtonsoft.Extensions;
using Skybrud.Essentials.Strings;
using Skybrud.Essentials.Threading;
using Skybrud.Essentials.Time;
using Umbraco.Cms.Core.Services;

namespace Limbo.Umbraco.DreamBroker.Services;

/// <summary>
/// Service for working with the DreamBroker integration.
/// </summary>
public class DreamBrokerService {

    private readonly IKeyValueService _keyValueService;

    #region Constructors

    /// <summary>
    /// Initializes a new instance based on the specified dependencies.
    /// </summary>
    /// <param name="keyValueService">A reference to the current <see cref="IKeyValueService"/>.</param>
    public DreamBrokerService(IKeyValueService keyValueService) {
        _keyValueService = keyValueService;
    }

    #endregion

    #region Member methods

    /// <summary>
    /// Adds a new channel to Umbraco.
    /// </summary>
    /// <param name="channelId">The DreamBroker ID of the channel.</param>
    /// <param name="name">A friendly name of the channel. The name doesn't have to match the channel's actual name.</param>
    /// <returns>An instance of <see cref="DreamBrokerChannel"/> representing the created channel.</returns>
    public virtual DreamBrokerChannel AddChannel(string channelId, string name) {

        // Prepare details for the new channel
        Guid key = Guid.NewGuid();
        EssentialsTime now = EssentialsTime.UtcNow;

        // Initialize a new channel
        DreamBrokerChannel channel = new(key, name, channelId, now, now);

        // Save the channel in Umbraco
        _keyValueService.SetValue($"Limbo.Umbraco.DreamBroker.Channels.{channel.Key}", JsonConvert.SerializeObject(channel));

        return channel;

    }

    /// <summary>
    /// Returns information about the channel stored in Umbraco.
    /// </summary>
    /// <param name="channelId">The ID or key of the channel.</param>
    /// <returns>An instance of <see cref="DreamBrokerChannel"/>, or <c>null</c> if not found.</returns>
    public virtual DreamBrokerChannel? GetChannel(string channelId) {
        if (string.IsNullOrWhiteSpace(channelId)) throw new ArgumentNullException(nameof(channelId));
        return GetChannels().FirstOrDefault(x => x.ChannelId == channelId || x.Key.ToString() == channelId);
    }

    /// <summary>
    /// Deletes the specified channel from Umbraco.
    /// </summary>
    /// <param name="channel">The channel to be deleted.</param>
    public virtual void DeleteChannel(DreamBrokerChannel channel) {
        if (channel == null) throw new ArgumentNullException(nameof(channel));
        _keyValueService.SetValue($"Limbo.Umbraco.DreamBroker.Channels.{channel.Key}", null!);
    }

    /// <summary>
    /// Returns a list of the DreamBroker channels added in Umbraco.
    /// </summary>
    /// <returns>A list of <see cref="DreamBrokerChannel"/>.</returns>
    public virtual IReadOnlyList<DreamBrokerChannel> GetChannels() {
        return _keyValueService
            .FindByKeyPrefix("Limbo.Umbraco.DreamBroker.Channels.")?.Values
            .Select(x => JsonUtils.ParseJsonObject(x!, DreamBrokerChannel.Parse)!)
            .ToArray() ?? [];
    }

    /// <summary>
    /// Attempts to determine the name of the DreamBroker channel with the specified <paramref name="channelId"/>.
    /// </summary>
    /// <param name="channelId">The DreamBroker ID of the channel.</param>
    /// <returns>The name of the channel if it could be determined; otherwise, <see langword="null"/>.</returns>
    /// <remarks>As DreamBroker doesn't have a public API, the name is scraped from the public channel page.</remarks>
    // [CHANGE: Umbraco 17 upgrade - moved here from Controllers/DreamBrokerController.cs so the HTTP calls all live in
    // the service] Related: Controllers/DreamBrokerController.cs, Models/Channels/DreamBrokerChannelDetails.cs
    public virtual async Task<string?> GetChannelName(string channelId) {

        if (string.IsNullOrWhiteSpace(channelId)) throw new ArgumentNullException(nameof(channelId));

        try {

            // Make the request to the "API"...
            IHttpResponse response = await HttpRequest
                .Get($"https://dreambroker.com/channel/{channelId}")
                .GetResponseAsync();

            // Should be 200 OK, otherwise we return null
            if (response.StatusCode != HttpStatusCode.OK) return null;

            // Parse the response body and look for the channel name in the JavaScript on the page
            return RegexUtils.IsMatch(response.Body, "channelTitle: '(.+?)',", out string name) ? name : null;

        } catch {

            // Return null if the request fails for any reason (e.g. the channel doesn't exist, or DreamBroker is down)
            return null;

        }

    }

    /// <summary>
    /// Returns a list of videos of the channel matching the specified <paramref name="channelId"/>.
    /// </summary>
    /// <param name="channelId">The ID of the channel.</param>
    /// <returns>A list of <see cref="VideoItem"/>.</returns>
    public virtual async Task<IReadOnlyList<VideoItem>> GetChannelVideos(string channelId) {

        // Validate the input
        if (string.IsNullOrWhiteSpace(channelId)) throw new ArgumentNullException(nameof(channelId));

        // Make the request to the "API"
        IHttpResponse response = await HttpRequest
            .Get($"https://www.dreambroker.com/channel/v2/{channelId}/searchresources?limit=1000&offset=0")
            .GetResponseAsync();

        // Parse the response and return the videos
        return JsonUtils
            .ParseJsonArray(response.Body, x => VideoItem.Parse(channelId, x))
            .Where(x => x.JObject.GetString("type") == "VIDEO")
            .ToArray();

    }

    /// <summary>
    /// Returns a list of videos of the specified <paramref name="channel"/>.
    /// </summary>
    /// <param name="channel">The channel.</param>
    /// <returns>A list of <see cref="VideoItem"/>.</returns>
    public virtual async Task<IReadOnlyList<VideoItem>> GetChannelVideos(DreamBrokerChannel channel) {
        ArgumentNullException.ThrowIfNull(channel);
        return await GetChannelVideos(channel.ChannelId);
    }

    /// <summary>
    /// Returns OEmbed details for the video matching the specified <paramref name="channelId"/> and <paramref name="videoId"/>.
    /// </summary>
    /// <param name="channelId">The ID of the channel.</param>
    /// <param name="videoId">The ID of the video.</param>
    /// <returns>An instance of <see cref="DreamBrokerOEmbed"/>.</returns>
    public virtual async Task<DreamBrokerOEmbed> GetOEmbed(string channelId, string videoId) {

        // Input validation
        ArgumentException.ThrowIfNullOrWhiteSpace(channelId);
        ArgumentException.ThrowIfNullOrWhiteSpace(videoId);

        // Initialize the query string
        IHttpQueryString query = new HttpQueryString {
            { "url", $"https://dreambroker.com/channel/{channelId}/{videoId}" },
            { "format", "json" }
        };

        // Get video information from the OEmbed endpoint
        IHttpResponse response = await HttpRequest
            .Get("https://dreambroker.com/channel/oembed", query)
            .GetResponseAsync();

        // Validate the response
        if (response.StatusCode != HttpStatusCode.OK) throw new DreamBrokerOEmbedException(channelId, videoId);

        // Parse the response body
        return JsonUtils.ParseJsonObject(response.Body, DreamBrokerOEmbed.Parse)!;

    }

    /// <summary>
    /// Attempts to look up the video identified by the specified <paramref name="source"/>, and return an instance of <see cref="DreamBrokerIntermediaryVideoValue"/> if successful. When serialize to JSON, the value equals the property value saved in the database for properties using the Dream Broker video data type.
    /// </summary>
    /// <param name="source">The source (URL) as entered by the user.</param>
    /// <returns>An instance of <see cref="DreamBrokerIntermediaryVideoValue"/> if successful; otherwise, <see langword="null"/>.</returns>
    public virtual async Task<DreamBrokerIntermediaryVideoValue?> GetIntermediaryVideoValue(string? source) {

        // Return null right away if no source
        if (string.IsNullOrWhiteSpace(source)) return null;

        // Throw an exception if the source is not valid
        if (!Uri.TryCreate(source, UriKind.Absolute, out Uri? uri)) throw new DreamBrokerInvalidSourceException(source);
        if (uri.Host != "dreambroker.com" && uri.Host != "www.dreambroker.com") throw new DreamBrokerInvalidUrlException(uri.ToString());
        if (!RegexUtils.IsMatch(uri.AbsolutePath, "^/channel/([a-z0-9]+)/([a-z0-9]+)$", out string channelId, out string videoId)) throw new DreamBrokerInvalidUrlException(uri.ToString());

        // As DreamBroker doesn't really have an API, we get all the videos of the channel via their internal API,
        // and then pick the video with the matching ID
        VideoItem? video = await GetChannelVideos(channelId).Then(r => r.FirstOrDefault(x => x.VideoId == videoId));
        if (video == null) throw new DreamBrokerVideoNotFoundException(videoId);

        return new DreamBrokerIntermediaryVideoValue(source, video);

    }

    #endregion

}