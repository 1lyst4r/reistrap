using System.Windows;

using Bloxstrap.Models.SettingTasks;

namespace Bloxstrap
{
    static class PolicyNotice
    {
        private static bool HasMods() => (App.Settings.Prop.ApplyModsToPlayer || App.Settings.Prop.ApplyModsToStudio)
            && Directory.Exists(Paths.Modifications)
            && Directory.EnumerateFiles(Paths.Modifications, "*", SearchOption.AllDirectories)
                .Any(x => !Path.GetRelativePath(Paths.Modifications, x).StartsWith("ClientSettings", StringComparison.OrdinalIgnoreCase));

        private static bool InUse() => App.Settings.Prop.MultiInstanceLaunching
            || App.Settings.Prop.CloseCrashHandler
            || App.Settings.Prop.BlockRobloxUpdates
            || !String.IsNullOrWhiteSpace(App.Settings.Prop.PlayerVersionOverride)
            || !String.IsNullOrWhiteSpace(App.Settings.Prop.StudioVersionOverride)
            || HasMods();

        public static bool IsBeingEnabled(IEnumerable<object> pendingTasks) => pendingTasks.Any(x =>
            x is EmojiModPresetTask emoji && emoji.NewState != default
            || x is ChannelTask channel && channel.Changed && channel.NewState.Trim().ToLowerInvariant() is not ("" or RobloxInterfaces.Deployment.DefaultChannel));

        public static void Show(bool enabled = false)
        {
            if (App.State.Prop.ShownPolicyNotice || App.LaunchSettings.QuietFlag.Active || !(enabled || InUse()))
                return;

            App.State.Prop.ShownPolicyNotice = true;
            App.State.Save();

            Frontend.ShowMessageBox(Strings.Dialog_PolicyNotice, MessageBoxImage.Warning);
        }
    }
}
