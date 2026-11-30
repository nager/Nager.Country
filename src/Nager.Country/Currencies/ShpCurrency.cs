namespace Nager.Country.Currencies
{
    /// <summary>
    /// Shp Currency
    /// </summary>
    public sealed class ShpCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "£";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "SHP";

        /// <inheritdoc/>
        public string NumericCode => "654";

        /// <inheritdoc/>
        public string Name => "Saint Helena pound";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
