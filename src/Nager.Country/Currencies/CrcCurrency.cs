namespace Nager.Country.Currencies
{
    /// <summary>
    /// Crc Currency
    /// </summary>
    public sealed class CrcCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "₡";

        /// <inheritdoc/>
        public string? Singular => "colón";

        /// <inheritdoc/>
        public string? Plural => "cólones";

        /// <inheritdoc/>
        public string IsoCode => "CRC";

        /// <inheritdoc/>
        public string NumericCode => "188";

        /// <inheritdoc/>
        public string Name => "Costa Rican colon";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
