using System.Windows;

using Bloxstrap.Models.SettingTasks.Base;

namespace Bloxstrap.Models.SettingTasks
{
    public class EmojiModPresetTask : EnumBaseTask<EmojiType>
    {
        private string _filePath => Path.Combine(Paths.Modifications, @"content\fonts\TwemojiMozilla.ttf");

        private IEnumerable<KeyValuePair<EmojiType, string>>? QueryCurrentValue()
        {
            if (!File.Exists(_filePath))
                return null;

            using var fileStream = File.OpenRead(_filePath);
            string hash = MD5Hash.Stringify(App.MD5Provider.ComputeHash(fileStream));

            return EmojiTypeEx.Hashes.Where(x => x.Value == hash);
        }

        public EmojiModPresetTask() : base("ModPreset", "EmojiFont")
        {
            var query = QueryCurrentValue();

            if (query is not null)
                OriginalState = query.FirstOrDefault().Key;
        }

        public static Task? Pending { get; private set; }

        public override void Execute()
        {
            const string LOG_IDENT = "EmojiModPresetTask::Execute";

            var query = QueryCurrentValue();

            if (NewState != EmojiType.Default && (query is null || query.FirstOrDefault().Key != NewState))
            {
                var state = NewState;

                Pending = Task.Run(async () =>
                {
                    try
                    {
                        byte[] font = await App.HttpClient.GetByteArrayAsync(state.GetUrl());

                        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                        Filesystem.AssertReadOnly(_filePath);
                        File.WriteAllBytes(_filePath, font);

                        OriginalState = state;
                    }
                    catch (Exception ex)
                    {
                        App.Logger.WriteException(LOG_IDENT, ex);

                        _ = Application.Current.Dispatcher.BeginInvoke(() => Frontend.ShowConnectivityDialog(
                            String.Format(Strings.Dialog_Connectivity_UnableToConnect, "GitHub"),
                            $"{Strings.Menu_Mods_Presets_EmojiType_Error}\n\n{Strings.Dialog_Connectivity_TryAgainLater}",
                            MessageBoxImage.Warning,
                            ex
                        ));
                    }
                });
            }
            else if (query is not null && query.Any())
            {
                Filesystem.AssertReadOnly(_filePath);
                File.Delete(_filePath);

                OriginalState = NewState;
            }
        }
    }
}
