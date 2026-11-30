namespace Nager.Country.Currencies
{
    /// <summary>
    /// Huf Currency
    /// </summary>
    public sealed class HufCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "Ft";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "HUF";

        /// <inheritdoc/>
        public string NumericCode => "348";

        /// <inheritdoc/>
        public string Name => "Hungarian Forint";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
