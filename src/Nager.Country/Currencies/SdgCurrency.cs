namespace Nager.Country.Currencies
{
    /// <summary>
    /// Sdg Currency
    /// </summary>
    public sealed class SdgCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "SDG";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "SDG";

        /// <inheritdoc/>
        public string NumericCode => "938";

        /// <inheritdoc/>
        public string Name => "Sudanese pound";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
