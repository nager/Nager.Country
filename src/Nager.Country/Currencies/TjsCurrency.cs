namespace Nager.Country.Currencies
{
    /// <summary>
    /// Tjs Currency
    /// </summary>
    public sealed class TjsCurrency : ICurrency
    {
        /// <inheritdoc/>
        public string? Symbol => "смн";

        /// <inheritdoc/>
        public string? Singular => null;

        /// <inheritdoc/>
        public string? Plural => null;

        /// <inheritdoc/>
        public string IsoCode => "TJS";

        /// <inheritdoc/>
        public string NumericCode => "972";

        /// <inheritdoc/>
        public string Name => "Tajikistani Somoni";

        /// <inheritdoc/>
        public int DecimalDigits => 2;
    }
}
