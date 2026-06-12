using DiscordRPC;
using DiscordRPC.Logging;
using System;

namespace V1PER_X_BASIC____OBB53
{
    /// <summary>
    /// Discord Rich Presence Manager
    /// Manages Discord RPC lifecycle and presence updates
    /// </summary>
    public class DiscordRpcManager : IDisposable
    {
        private DiscordRpcClient _client;
        private bool _isRunning = false;
        private DateTime _startTime;

        // ✅ Replace with your Discord Application Client ID
        // Get it from: https://discord.com/developers/applications
        private const string CLIENT_ID = "Your Client or application ID";

        public bool IsRunning => _isRunning;

        public void Initialize()
        {
            _client = new DiscordRpcClient(CLIENT_ID);

            // Optional: Enable logging (helpful during development)
            _client.Logger = new ConsoleLogger() { Level = LogLevel.Warning };

            // Event handlers
            _client.OnReady += (sender, e) =>
            {
                Console.WriteLine($"[Discord RPC] Connected as {e.User.Username}");
                _isRunning = true;
            };

            _client.OnError += (sender, e) =>
            {
                Console.WriteLine($"[Discord RPC] Error: {e.Message}");
            };

            _client.OnClose += (sender, e) =>
            {
                Console.WriteLine("[Discord RPC] Connection closed.");
                _isRunning = false;
            };

            _client.Initialize();
            _startTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Set Rich Presence with full details
        /// </summary>
        public void SetPresence(
         string details,
         string state,
         string largeImageKey = "v1perx_logo",
         string largeImageText = "V1PER X BASIC")
        {
            if (_client == null || !_client.IsInitialized)
                return;

            var presence = new RichPresence()
            {
                Details = details,
                State = state,

                Assets = new Assets()
                {
                    LargeImageKey = largeImageKey,
                    LargeImageText = largeImageText
                },

                Timestamps = new Timestamps()
                {
                    Start = _startTime
                },

            };

            _client.SetPresence(presence);
        }

        /// <summary>
        /// Update only Details and State (keeps timer running)
        /// </summary>
        public void UpdateStatus(string details, string state)
        {
            if (_client == null || !_client.IsInitialized) return;
            _client.UpdateDetails(details);
            _client.UpdateState(state);
        }

        /// <summary>
        /// Clear / Hide Rich Presence from Discord
        /// </summary>
        public void ClearPresence()
        {
            if (_client == null || !_client.IsInitialized) return;
            _client.ClearPresence();
        }

        /// <summary>
        /// Fully disconnect from Discord RPC
        /// </summary>
        public void Shutdown()
        {
            if (_client != null && _client.IsInitialized)
            {
                _client.ClearPresence();
                _client.Deinitialize();
                _isRunning = false;
            }
        }

        public void Dispose()
        {
            Shutdown();
            _client?.Dispose();
        }
    }
}
