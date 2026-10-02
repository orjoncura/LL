using Google.Apis.Auth.OAuth2;
using Google.Cloud.TextToSpeech.V1;
using LL.Core.Constants;
using LL.Core.Enums;
using LL.Core.Interfaces.Extensions;
using Microsoft.Extensions.Configuration;

namespace LL.Resources.Services;

public class TextToSpeechService(IConfiguration configuration) : ITextToSpeechService
{
    public byte[] CreateAudio(string text, LanguageEnum lang)
    {
        var rawJson = configuration[Secrets.GoogleCredentialsJson] ?? string.Empty;
        
        var credentials = CredentialFactory.FromJson<ServiceAccountCredential>(rawJson).ToGoogleCredential();
        var client = new TextToSpeechClientBuilder { Credential = credentials }.Build();
        
        var input = new SynthesisInput
        {
            Text = text
        };

        var voice = new VoiceSelectionParams
        {
            LanguageCode = GetLanguageCode(lang),
            SsmlGender = SsmlVoiceGender.Female
        };

        var config = new AudioConfig
        {
            AudioEncoding = AudioEncoding.Mp3
        };

        var response = client.SynthesizeSpeech(input, voice, config);
        return response.AudioContent.ToByteArray();
    }
     
    private static string GetLanguageCode(LanguageEnum lang) => lang switch
    {
        LanguageEnum.Albanian => "sq-AL",
        LanguageEnum.Arabic => "ar",
        LanguageEnum.Bengali => "bn-IN",
        LanguageEnum.Chinese => "zh-CN",
        LanguageEnum.Dutch => "nl-NL",
        LanguageEnum.French => "fr-FR",
        LanguageEnum.German => "de-DE",
        LanguageEnum.Greek => "el-GR",
        LanguageEnum.Hebrew => "he-IL",
        LanguageEnum.Hindi => "hi-IN",
        LanguageEnum.Indonesian => "id-ID",
        LanguageEnum.Italian => "it-IT",
        LanguageEnum.Japanese => "ja-JP",
        LanguageEnum.Korean => "ko-KR",
        LanguageEnum.Malay => "ms-MY",
        LanguageEnum.Persian => "fa-IR",
        LanguageEnum.Polish => "pl-PL",
        LanguageEnum.Portuguese => "pt-PT",
        LanguageEnum.Romanian => "ro-RO",
        LanguageEnum.Russian => "ru-RU",
        LanguageEnum.Spanish => "es-ES",
        LanguageEnum.Swahili => "sw",
        LanguageEnum.Swedish => "sv-SE",
        LanguageEnum.Tamil => "ta-IN",
        LanguageEnum.Thai => "th-TH",
        LanguageEnum.Turkish => "tr-TR",
        LanguageEnum.Ukrainian => "uk-UA",
        LanguageEnum.Urdu => "ur-PK",
        LanguageEnum.Vietnamese => "vi-VN",
        _ => "en-US"
    };
}