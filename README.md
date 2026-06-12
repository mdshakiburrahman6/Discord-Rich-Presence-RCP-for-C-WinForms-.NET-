# 🎮 DiscordRpcManager — Discord Rich Presence for WinForms (.NET)

<!-- ──────────────────────────────────────────────────────────────
  ✏️  CHANGE THIS: Your project name & short description
────────────────────────────────────────────────────────────── -->
A lightweight, plug-and-play **Discord Rich Presence** manager for **V1PER X BASIC** (WinForms / .NET).  
Easily show custom status, app logo, and elapsed time on your Discord profile while the app is running.

---

## ✨ Features

- ✅ Auto-connect to Discord on app launch
- ✅ Show custom **Details** and **State** text
- ✅ Display app **logo / image** from Discord Developer Portal
- ✅ Live **elapsed timer** (starts when app opens)
- ✅ Toggle RPC **Show / Hide** without restarting
- ✅ Clean **Shutdown & Dispose** on close
- ✅ Error-safe — won't crash if Discord is not open

---

## 📦 Requirements

- .NET Framework 4.7.2+ or .NET 6/7/8 (WinForms)
- [discord-rpc-csharp] NuGet package
- Discord desktop app running on the user's PC

---

## 🚀 Installation

### Step 1 — Install NuGet Package

In **Visual Studio**, open Package Manager Console and run:

```
Install-Package DiscordRichPresence
```

Or via NuGet GUI: search for `DiscordRichPresence` by Lachee.

---

### Step 2 — Add `DiscordRpcManager.cs` to your project

Copy `DiscordRpcManager.cs` into your project and make sure the **namespace matches** your project:

```csharp
// ✏️ CHANGE THIS: Replace with your actual project namespace
namespace V1PER_X_BASIC____OBB53
```

---

### Step 3 — Set your Discord Application Client ID

1. Go to [https://discord.com/developers/applications](https://discord.com/developers/applications)
2. Create a new application (or use existing)
3. Copy the **Application ID**
4. Paste it in `DiscordRpcManager.cs`:

```csharp
// ✏️ CHANGE THIS: Your Discord Application Client ID
private const string CLIENT_ID = "Your Client or application ID";
```

---

### Step 4 — Upload your app logo to Discord

1. In Developer Portal → your app → **Rich Presence → Art Assets**
2. Upload your logo image
3. Set the **Asset Key** name (e.g. `v1perx_logo`)
4. Use that key in `SetPresence()`:

```csharp
// ✏️ CHANGE THIS: Your uploaded image asset key and hover text
_discordRpc.SetPresence(
    details: "Whatsapp: 01721244430",   // ✏️ CHANGE: shown as top line in Discord status
    state: "Active",                     // ✏️ CHANGE: shown as second line
    largeImageKey: "v1perx_logo",        // ✏️ CHANGE: your Discord asset key
    largeImageText: "V1PER X BASIC"      // ✏️ CHANGE: tooltip text on hover over logo
);
```

---

## 🔧 Integration Guide (WinForms)

### In your `Main` Form (partial class) — add fields:

```csharp
// Discord RPC
private DiscordRpcManager _discordRpc;
private bool _rpcHidden = false;
```

### In Form constructor:

```csharp
public Main()
{
    InitializeComponent();
    this.DoubleBuffered = true;
    InitializeParticles();
    SetupTimer();
    InitDiscord(); // Discord RPC initialize
}
```

### Add `InitDiscord()` method:

```csharp
private void InitDiscord()
{
    try
    {
        _discordRpc = new DiscordRpcManager();
        _discordRpc.Initialize();

        _discordRpc.SetPresence(
            details: "Whatsapp: 01721244430",  // ✏️ CHANGE: your contact / status line
            state: "Active"                     // ✏️ CHANGE: current state text
        );
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Discord RPC Error:\n{ex.Message}",
                        "Discord RPC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
```

### In Close Button:

```csharp
_discordRpc?.Shutdown();
_discordRpc?.Dispose();
```

### In Hide/Show Toggle Button (`btnToggleRpc`):

```csharp
if (_discordRpc == null) return;

if (btnToggleRpc.Checked)
{
    // Hide RPC from Discord
    _discordRpc.ClearPresence();
    _rpcHidden = true;
    btnToggleRpc.Text = "👁  Show RPC";
}
else
{
    // Show RPC again
    _discordRpc.SetPresence(
        details: "Whatsapp: 01721244430",  // ✏️ CHANGE: same as InitDiscord()
        state: "Active"                     // ✏️ CHANGE: same as InitDiscord()
    );
    _rpcHidden = false;
    btnToggleRpc.Text = "🙈  Hide RPC";
}
```

---

## 📋 Quick Reference — What to Change for a New Project

| Location | What to Change |
|---|---|
| `DiscordRpcManager.cs` → `CLIENT_ID` | Your Discord App's Application ID |
| `DiscordRpcManager.cs` → namespace | Your project's namespace |
| `SetPresence()` → `details` | Top status line (e.g. contact, feature name) |
| `SetPresence()` → `state` | Second status line (e.g. "Active", "In Menu") |
| `SetPresence()` → `largeImageKey` | Your uploaded Discord asset key name |
| `SetPresence()` → `largeImageText` | Tooltip shown on logo hover |

---

## 📁 File Structure

```
YourProject/
├── DiscordRpcManager.cs   ← Drop this in your project
├── Main.cs                ← Integration code goes here
└── ...
```

---

## 📄 License

<!-- ✏️ CHANGE THIS: Add your preferred license or remove this section -->
MIT License — Free to use and modify.

---

Made with ❤️ by **MD Shakibr Rahman Shakib**  
📞 WhatsApp: `01721244430`
