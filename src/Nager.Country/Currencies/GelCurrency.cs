namespace Nager.Country.Currencies
{
    /// <summary>
    /// Gel Currency
    /// </summary>
    public sealed class GelCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "₾";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "GEL";

        /// <inheritdoc/>
        public string NumericCode => "981";

        /// <inheritdoc/>
        public string Name => "Georgian Lari";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
