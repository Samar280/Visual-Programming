using System;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>يرث RateFileReader ويحوّل نص JSON إلى كائن.</summary>
    public class JsonRateFileReader : RateFileReader
    {
        protected override RateFileData Parse(string text)
        {
            try
            {
                return new JavaScriptSerializer().Deserialize<RateFileData>(text);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("محتوى JSON غير صالح.", ex);
            }
        }
    }
}
