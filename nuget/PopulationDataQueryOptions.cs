using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.PopulationData
{
    /// <summary>
    /// Query options for the Population Data API
    /// </summary>
    public class PopulationDataQueryOptions
    {
        /// <summary>
        /// ISO 2 or 3-letter country code (e.g., US, USA, GB, GBR) or the English country name (e.g., Germany). UK is accepted for GB
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// Specific year to retrieve data for (1960-present). Returns latest if not specified.
        /// </summary>
        [JsonProperty("year")]
        public int? Year { get; set; }
    }
}
