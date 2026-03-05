using System.Collections.Generic;
using Newtonsoft.Json;
using Supabase.Realtime.Broadcast;
using Supabase.Realtime.PostgresChanges;
using Supabase.Realtime.Presence;

namespace Supabase.Realtime.Channel;

internal class JoinPush
{
	[JsonProperty("config")]
	public JoinPushConfig Config { get; private set; }
	
	[JsonProperty("access_token")]
	public string? AccessToken { get; private set; }

	public JoinPush(BroadcastOptions? broadcastOptions = null, PresenceOptions? presenceOptions = null,
		List<PostgresChangesOptions>? postgresChangesOptions = null, bool? isPrivate = null, string? accessToken = null)
	{
		Config = new JoinPushConfig
		{
			Broadcast = broadcastOptions,
			Presence = presenceOptions,
			PostgresChanges = postgresChangesOptions ?? new List<PostgresChangesOptions>(),
			IsPrivate = isPrivate	
		};
		AccessToken = accessToken;
	}

	internal class JoinPushConfig
	{
		[JsonProperty("broadcast", NullValueHandling = NullValueHandling.Ignore)]
		public BroadcastOptions? Broadcast { get; set; }

		[JsonProperty("presence", NullValueHandling = NullValueHandling.Ignore)]
		public PresenceOptions? Presence { get; set; }

		[JsonProperty("postgres_changes", NullValueHandling = NullValueHandling.Ignore)]
		public List<PostgresChangesOptions> PostgresChanges { get; set; } = new List<PostgresChangesOptions> { };
		
		[JsonProperty("private", NullValueHandling = NullValueHandling.Ignore)]
		public bool? IsPrivate { get; set; }
	}
}