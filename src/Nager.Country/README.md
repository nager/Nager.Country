# Nager.Country

Country data for .NET as strongly typed objects. ISO 3166-1 codes, names, region, borders, currencies (ISO 4217), top-level domains and calling codes for **250 countries and territories**. No database, no web requests, no configuration: all data is compiled into the assembly.

Supports .NET 10, .NET 9, .NET Standard 2.0 / 2.1 and .NET Framework 4.8.

## What's included

| Property | Example (Germany) |
| --- | --- |
| `CommonName` | Germany |
| `OfficialName` | Federal Republic of Germany |
| `NativeName` | Deutschland |
| `Slug` | germany |
| `Alpha2Code` / `Alpha3Code` / `NumericCode` | `DE` / `DEU` / `276` |
| `Region` / `SubRegion` | `Europe` / `WesternEurope` |
| `BorderCountries` | `AT`, `BE`, `CZ`, `DK`, `FR`, `LU`, `NL`, `PL`, `CH` |
| `Currencies` | EUR (symbol, name, ISO numeric code, decimal digits) |
| `TLD` | .de |
| `CallingCodes` | 49 |

## Usage

```cs
using Nager.Country;

ICountryProvider countryProvider = new CountryProvider();

// Lookup by ISO 3166-1 alpha-2 or alpha-3 code (string, case-insensitive)
var germany = countryProvider.GetCountry("de");

// Lookup by strongly typed code
var austria = countryProvider.GetCountry(Alpha2Code.AT);
var france = countryProvider.GetCountry(Alpha3Code.FRA);

// Lookup by name (common, official or native name)
var swiss = countryProvider.GetCountryByName("Schweiz");

// Lookup without exception
if (countryProvider.TryGetCountry("xx", out var countryInfo))
{
    // ...
}

// All 250 countries and territories
var countries = countryProvider.GetCountries();
```

`GetCountry` and `GetCountryByName` throw an `UnknownCountryException` if no country matches. Use the `TryGet...` methods to avoid exceptions. On .NET Standard 2.1 and newer, `TryGetCountryByName` and `TryGetCountryBySlug` are available as well.

### Currencies

All ISO 4217 currencies are available through `CurrencyProvider`, independent of a country:

```cs
var euro = CurrencyProvider.Eur;
// euro.IsoCode       -> EUR
// euro.NumericCode   -> 978
// euro.Symbol        -> €
// euro.DecimalDigits -> 2
```

## Translations

Need country names in other languages, e.g. *Allemagne*, *Alemania* or *ドイツ*? Install [Nager.Country.Translation](https://www.nuget.org/packages/Nager.Country.Translation). It adds the names of all countries in 49 languages and lookup by translated name.

## JSON export

The same dataset is also available as JSON files: [countries.zip](https://github.com/nager/Nager.Country/releases/latest/download/countries.zip) from the latest release.

## Links

- Source code and issues: [github.com/nager/Nager.Country](https://github.com/nager/Nager.Country)
- The project is free for commercial use. If you use it in a commercial product, please consider [sponsoring](https://github.com/sponsors/nager) its maintenance.
