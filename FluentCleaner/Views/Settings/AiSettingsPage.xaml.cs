using FluentCleaner.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FluentCleaner.Views.Settings;

// Settings > AI;one key per provider, switching never drops an unsaved edit
public sealed partial class AiSettingsPage : Page
{
    private bool _pageReady;   // filling the provider box fires SelectionChanged, ignore that
    private string _groqKey = "";
    private string _openAiKey = "";
    private string _anthropicKey = "";
    private string _currentProvider = "Groq";

    public AiSettingsPage()
    {
        InitializeComponent();
        AiProviderBox.ItemsSource = new[] { "Groq", "OpenAI", "Anthropic" };
        Loaded += (_, _) =>
        {
            _pageReady = false;
            LoadAiSettings();
            _pageReady = true;
        };
    }

    private void LoadAiSettings()
    {
        _groqKey = AppSettings.Instance.GroqApiKey ?? "";
        _openAiKey = AppSettings.Instance.OpenAiApiKey ?? "";
        _anthropicKey = AppSettings.Instance.AnthropicApiKey ?? "";
        _currentProvider = AppSettings.Instance.AiProvider is "OpenAI" or "Anthropic"
            ? AppSettings.Instance.AiProvider : "Groq";

        AiProviderBox.SelectedItem = _currentProvider;
        ApplyProviderToUi();
    }

    private void AiProvider_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_pageReady) return;

        StashCurrentKey();
        _currentProvider = AiProviderBox.SelectedItem as string ?? "Groq";
        ApplyProviderToUi();

        AppSettings.Instance.AiProvider = _currentProvider;
        AppSettings.Instance.Save();
    }

    private void StashCurrentKey()
    {
        switch (_currentProvider)
        {
            case "OpenAI": _openAiKey = ApiKeyBox.Password.Trim(); break;
            case "Anthropic": _anthropicKey = ApiKeyBox.Password.Trim(); break;
            default: _groqKey = ApiKeyBox.Password.Trim(); break;
        }
    }

    private void ApplyProviderToUi()
    {
        (ApiKeyBox.Password, ApiKeyBox.PlaceholderText, btnGetApiKey.NavigateUri) = _currentProvider switch
        {
            "OpenAI"    => (_openAiKey, "sk-...", new Uri("https://platform.openai.com/api-keys")),
            "Anthropic" => (_anthropicKey, "sk-ant-...", new Uri("https://console.anthropic.com/settings/keys")),
            _           => (_groqKey, "gsk_...", new Uri("https://console.groq.com/keys")),
        };

        lblApiTestResult.Text = "";
        lblApiTestResult.Visibility = Visibility.Collapsed;
    }

    // Saves every provider key so switching providers never drops an edit.
    private void ApiKeySave_Click(object sender, RoutedEventArgs e)
    {
        StashCurrentKey();
        AppSettings.Instance.AiProvider = _currentProvider;
        AppSettings.Instance.GroqApiKey = _groqKey.Length == 0 ? null : _groqKey;
        AppSettings.Instance.OpenAiApiKey = _openAiKey.Length == 0 ? null : _openAiKey;
        AppSettings.Instance.AnthropicApiKey = _anthropicKey.Length == 0 ? null : _anthropicKey;
        AppSettings.Instance.Save();
    }

    // Sends one short request instead of accepting a key based on its prefix.
    private async void ApiKeyTest_Click(object sender, RoutedEventArgs e)
    {
        var key = ApiKeyBox.Password.Trim();
        if (string.IsNullOrWhiteSpace(key)) { lblApiTestResult.Text = ResourceService.Get("St_ApiKeyMissing"); lblApiTestResult.Visibility = Visibility.Visible; return; }

        btnTestKey.IsEnabled        = false;
        lblApiTestResult.Text       = ResourceService.Get("St_ApiKeyTesting");
        lblApiTestResult.Visibility = Visibility.Visible;
        try
        {
            lblApiTestResult.Text = await AiExplainer.TestKeyAsync(key, _currentProvider);
        }
        catch (Exception ex) { lblApiTestResult.Text = ex.Message; }
        finally { btnTestKey.IsEnabled = true; }
    }
}
