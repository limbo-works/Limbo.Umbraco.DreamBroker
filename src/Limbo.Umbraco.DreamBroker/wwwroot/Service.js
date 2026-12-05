import { umbHttpClient } from "@umbraco-cms/backoffice/http-client";

const path = "/umbraco/management/api/v1/limbo/dreambroker";

async function request(url, method = "GET", query) {

    return await umbHttpClient.request({
        url: `${path}${url}`,
        method,
        query,
        security: [{ type: "http", scheme: "bearer" }],
        throwOnError: true
    });

}

export class DreamBrokerService {

    static async getServerVariables() {
        const { data } = await request("/serverVariables");
        return data;
    }

    /** Returns the DreamBroker channels that have been added to Umbraco. */
    static async getChannels() {
        const { data } = await request("/channels");
        return data;
    }

    /** Adds a channel to Umbraco. */
    static async addChannel(channelId, name) {
        const { data } = await request("/channels", "POST", { channelId, name });
        return data;
    }

    /** Removes a channel from Umbraco. */
    static async deleteChannel(channelId) {
        const { response } = await request(`/channels/${encodeURIComponent(channelId)}`, "DELETE");
        return response;
    }

    /** Returns the videos of all channels added to Umbraco, optionally filtered by title or ID. */
    static async getVideos(text) {
        const { data } = await request("/videos", "GET", text ? { text } : undefined);
        return data;
    }

    /** Returns a single video, along with details about its channel. */
    static async getVideo(channelId, videoId) {
        const { data } = await request("/video", "GET", { channelId, videoId });
        return data;
    }

    /** Returns the URL of the video on dreambroker.com. */
    static getVideoUrl(channelId, videoId) {
        if (!channelId || !videoId) return null;
        return `https://www.dreambroker.com/channel/${channelId}/${videoId}`;
    }

    /** Returns a thumbnail object for the video. */
    static getThumbnail(channelId, videoId, width = 203, height = 114) {
        if (!channelId || !videoId) return null;
        return {
            url: `https://dreambroker.com/channel/${channelId}/${videoId}/get/poster/${width}x${height}.jpg?crop=true`,
            width,
            height
        };
    }

    /** Parses a DreamBroker video URL into its channel and video IDs. */
    static parseSource(source) {
        if (!source) return null;
        const trimmed = source.trim().replace(/\/$/, "");
        const m = trimmed.match(/^https:\/\/(?:www\.)?dreambroker\.com\/channel\/([a-z0-9]+)\/([a-z0-9]+)/i);
        return m ? { channelId: m[1], videoId: m[2] } : null;
    }

}

export default DreamBrokerService;