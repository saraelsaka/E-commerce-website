namespace Voltix.Services.Helpers
{
    /// <summary>
    /// One price range in the filter column. Code is what travels in the URL,
    /// Label is the English text the page prints (i18n.js translates it).
    /// </summary>
    public class PriceBand
    {
        public string Code { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public decimal Min { get; set; }

        /// <summary>The upper edge. Ignored when OpenEnded is true.</summary>
        public decimal Max { get; set; }

        /// <summary>
        /// True for the last band ("30,000 and above"): the query then only asks
        /// for Price &gt;= Min. A top edge of 99,999,999.99 would still be a decimal
        /// parameter, and Price is decimal(10,2), so the safest thing is no edge.
        /// </summary>
        public bool OpenEnded { get; set; }
    }

    public static class PriceBands
    {
        public static List<PriceBand> All()
        {
            return new List<PriceBand>
            {
                new PriceBand { Code = "under-5000", Label = "Under 5,000 LE", Min = 0, Max = 5000 },
                new PriceBand { Code = "5000-15000", Label = "5,000 to 15,000 LE", Min = 5000, Max = 15000 },
                new PriceBand { Code = "15000-30000", Label = "15,000 to 30,000 LE", Min = 15000, Max = 30000 },
                new PriceBand { Code = "over-30000", Label = "30,000 LE and above", Min = 30000, Max = 99999999.99m, OpenEnded = true }
            };
        }

        public static PriceBand? Find(string code)
        {
            foreach (var band in All())
            {
                if (band.Code == code)
                {
                    return band;
                }
            }

            return null;
        }
    }
}
