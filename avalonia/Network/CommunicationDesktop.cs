using Avalonia.Controls;
using Avalonia.Threading;

namespace ShareFileWatch;

/// <summary>通信マップ、定義エディター、通信模擬パネルを一つのプロセスで提供する。</summary>
internal sealed class CommunicationDesktop
{
    private readonly StandaloneDesktopSettings _settings;
    private readonly CommunicationIntegrationSettings _integrations;
    private CommunicationMapWindow? _map;
    private MessageDefinitionWindow? _definitions;

    internal CommunicationDesktop(string directory)
    {
        _settings = new(directory);
        _integrations = new(_settings.State, _settings.Save);
    }

    internal CommunicationMapWindow CreateMainWindow()
    {
        var window = new CommunicationMapWindow(ToolsMenu, owner => _settings.Button(owner, IntegrationControls));
        _map = window;
        window.Closed += (_, _) => _map = null;
        return window;
    }

    private Button ToolsMenu() => WindowCommandBar.ToolsMenu(null, null, null, ShowMap, ShowDefinitions, null);

    private Control[] IntegrationControls(Window owner) =>
        [_integrations.BuildNameTranslationOptions(), _integrations.BuildTrafficNodeOptions(owner)];

    private void ShowMap()
    {
        if (_map is null) CreateMainWindow().Show();
        Activate(_map!);
    }

    private void ShowDefinitions()
    {
        if (_definitions is null)
        {
            var view = new MessageDefinitionView(TrafficLabIntegration.RegistrationDirectory)
            {
                TranslationOptions = () => _settings.State.NameTranslation,
                DesignChecksOff = () => _settings.State.MessageDesignChecksOff ?? [],
                SaveDesignChecksOff = off =>
                {
                    _settings.State.MessageDesignChecksOff = off.Length == 0 ? null : off;
                    _settings.Save();
                },
                OpenTranslationSettings = owner => _settings.Show(owner, IntegrationControls),
                SaveTranslationOptions = options =>
                {
                    _settings.State.NameTranslation = options;
                    _settings.Save();
                }
            };
            var window = new MessageDefinitionWindow(view, new ToolWindowCommands(owner => _settings.Button(owner, IntegrationControls), ToolsMenu));
            _definitions = window;
            window.Saved += () => _map?.ReloadMessageDefinitions();
            window.Closed += (_, _) => _definitions = null;
            window.Show();
        }
        Activate(_definitions);
    }

    private static void Activate(Window window)
    {
        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
    }
}
