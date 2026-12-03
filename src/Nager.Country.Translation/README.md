# Nager.Country.Translation

Translated country names and language names for [Nager.Country](https://www.nuget.org/packages/Nager.Country). Get the name of every one of the **250 countries and territories in 49 languages**, translate names of **184 ISO 639-1 languages**, and find countries by their localized name. All data is compiled into the assembly, no web requests needed.

Supports .NET 10, .NET 9, .NET Standard 2.0 / 2.1 and .NET Framework 4.8.

Supported languages for country names:
Arabic, Armenian, Azerbaijani, Belarusian, Bosnian, Bulgarian, Catalan, Chinese, Croatian, Czech, Danish, Dutch, English, Estonian, Finnish, French, Georgian, German, Greek, Hebrew, Hindi, Hungarian, Icelandic, Indonesian, Italian, Japanese, Kazakh, Korean, Kyrgyz, Latvian, Lithuanian, Macedonian, Mongolian, Norwegian (incl. Bokmål and Nynorsk), Persian, Polish, Portuguese, Romanian, Russian, Serbian, Slovak, Slovenian, Spanish, Swedish, Turkish, Ukrainian, Uzbek.

## Usage

### Country name in a specific language

```cs
using System.Globalization;
using Nager.Country;
using Nager.Country.Translation;

var translationProvider = new TranslationProvider();

translationProvider.GetCountryTranslatedName(Alpha2Code.DE, LanguageCode.FR); // Allemagne
translationProvider.GetCountryTranslatedName("ESP", "de");                    // Spanien

// Use the language of a culture, with a fallback if the language is not supported
var name = translationProvider.GetCountryTranslatedName(
    Alpha2Code.AT,
    CultureInfo.CurrentUICulture,
    LanguageCode.EN);
```

### All translations of a country

```cs
var countryTranslation = translationProvider.GetCountryTranslation(Alpha2Code.CH);
if (countryTranslation is not null)
{
    foreach (var translation in countryTranslation.Translations)
    {
        // translation.LanguageCode -> DE, translation.Name -> Schweiz
    }
}
```

### Find a country by its localized name

`GetCountryByNameConsiderTranslation` is an extension method for `ICountryProvider`. It checks the common name, the official name and all translations, and returns `null` if nothing matches.

```cs
ICountryProvider countryProvider = new CountryProvider();
var countryInfo = countryProvider.GetCountryByNameConsiderTranslation("Germania");
// countryInfo.Alpha2Code -> DE
```

### Language names

```cs
// All languages with their names and translations
var languages = translationProvider.GetLanguages();

var german = translationProvider.GetLanguage(LanguageCode.DE);
// german.CommonName -> German
// german.Translations -> names of the language in other languages
```

## Links

- Base package: [Nager.Country](https://www.nuget.org/packages/Nager.Country)
- Source code and issues: [github.com/nager/Nager.Country](https://github.com/nager/Nager.Country)
- The project is free for commercial use. If you use it in a commercial product, please consider [sponsoring](https://github.com/sponsors/nager) its maintenance.
