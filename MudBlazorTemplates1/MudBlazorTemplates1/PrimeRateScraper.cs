using HtmlAgilityPack;
using System.Net.Http;
using System.Threading.Tasks;

using MudBlazorTemplates1;

namespace  MudBlazorTemplates1
{
    public class PrimeRateScraper
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<PrimeRate> GetRatesAsync()
        {
            var url = "https://www.bankrate.com/rates/interest-rates/prime-rate/";
            var response = await client.GetStringAsync(url);


            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(response);

            // Adjust the XPath to match the location of the prime rate on the page
            //var primeRateNode = htmlDoc.DocumentNode.SelectSingleNode("//XPath_to_prime_rate");
            var primeRateNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id='main-content']/div[1]/div[2]/div[1]/div[1]/span");
            // Replace with the actual XPaths you copied
            var wsjPrimeRateNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id='main-content']/div[1]/div[2]/div[1]/div[1]/span");
            var fedDiscountRateNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id='main-content']/div[1]/div[2]/div[1]/div[1]/span");
            var fedFundsRateNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id='main-content']/div[1]/div[2]/div[1]/div[1]/span");


            return new PrimeRate
            {
                WSJPrimeRate = wsjPrimeRateNode?.InnerText.Trim(),
                FedDiscountRate = fedDiscountRateNode?.InnerText.Trim(),
                FedFundsRate = fedFundsRateNode?.InnerText.Trim()
            };
        }
    }

}