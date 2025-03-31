using System;
using System.Net;
using HtmlAgilityPack;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;
using Bloomberglp.Blpapi;
using System.Configuration.Assemblies;


//class Program
//{
//    static async Task Main()
//    {
       

class Program
    {
        static void Main(string[] args)
        {
            SessionOptions sessionOptions = new SessionOptions
            {
                ServerHost = "localhost",
                ServerPort = 8194
            };

            Session session = new Session(sessionOptions);
        Identity identity = session.CreateIdentity();
        Service authService = session.GetService("//blp/apiauth");
        //Request authRequest = authService.CreateAuthorizationRequest();
        Request authRequest = authService.CreateAuthorizationRequest();
        authRequest.Set("token", "your_generated_token");
        authRequest.Set("applicationName", "your_application_name");
       
        // Add other necessary parameters
        session.SendAuthorizationRequest(authRequest, identity, new CorrelationID(), "your_request_label");
        //session.SendAuthorizationRequest(authRequest, identity, 125421, requestLabel);
        // Add other necessary parameters

        //CorrelationID id = 
        // Add necessary authorization parameters to authRequest

        try
        {
            if (!session.Start())
            {
                Console.WriteLine("Failed to start session.");
                return;
            }

            if (!session.OpenService("//blp/refdata"))
            {
                Console.WriteLine("Failed to open service.");
                return;
            }

            Service refDataService = session.GetService("//blp/refdata");
            Request request = refDataService.CreateRequest("ReferenceDataRequest");
            request.Append("securities", "BSBYON:IND");
            request.Append("fields", "PX_LAST");

            CorrelationID requestID = new CorrelationID(1);
            session.SendRequest(request, requestID);

            while (true)
            {
                Event eventObj = session.NextEvent();
                foreach (Message msg in eventObj)
                {
                    if (eventObj.Type == Event.EventType.RESPONSE || eventObj.Type == Event.EventType.PARTIAL_RESPONSE)
                    {
                        Console.WriteLine(msg);
                    }
                }
                if (eventObj.Type == Event.EventType.RESPONSE)
                {
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
        }
        finally
        {
            session.Stop();
        }
    }
    }

    //string url = "https://www.fhlbdm.com/products-services/advances/"; // Replace with your webpage URL
    //string filePath = @"C:\Users\jason\source\repos\RateFinder\RateFinder\Download\.xlsx"; // Replace with your desired save path
    //                                                                                       // Ensure the directory exists


    //var options = new ChromeOptions();
    //options.AddArgument("headless"); // Run in headless mode
    //options.AddArgument("disable-gpu"); // Disable GPU acceleration

    //using (var driver = new ChromeDriver(options))
    //{
    //    driver.Navigate().GoToUrl("https://example.com");

    //    // Extract the value of the div with data-component="sized-price"
    //    var priceElement = driver.FindElement(By.CssSelector("div[data-component='sized-price']"));
    //    var priceValue = priceElement.Text;

    //    // Extract the datetime attribute of the time element
    //    var timeElement = driver.FindElement(By.CssSelector("time.timestamp_timeStamp__oDlaI"));
    //    var dateTimeValue = timeElement.GetAttribute("datetime");

    //    Console.WriteLine($"Price: {priceValue}");
    //    Console.WriteLine($"DateTime: {dateTimeValue}");
    //}

    // Load the webpage
    //HtmlWeb web = new HtmlWeb();
    //HtmlDocument doc = web.Load(url);

    //// Find the link to the Excel file
    //var linkNode = doc.DocumentNode.SelectSingleNode("//a[contains(@href, 'print')]");
    //if (linkNode != null)
    //{
    //    string fileUrl = linkNode.GetAttributeValue("href", string.Empty);
    //    if (!string.IsNullOrEmpty(fileUrl))
    //    {
    //        using (WebClient webClient = new WebClient())
    //        {

    //            webClient.DownloadFile(fileUrl, filePath);
    //        }
    //        Console.WriteLine("Download complete!");
    //    }
    //    else
    //    {
    //        Console.WriteLine("Excel file link not found.");
    //    }
    //    using (HttpClient client = new HttpClient())
    //    {
    //        var formData = new MultipartFormDataContent();
    //        formData.Add(new StringContent("ctl00$cph_main_content$uclContentPage$uclRates$uclRatesFull$lbtnExcel"), "__EVENTTARGET");
    //        formData.Add(new StringContent(""), "__EVENTARGUMENT");

    //        var response = await client.PostAsync(url, formData);
    //        response.EnsureSuccessStatusCode();

    //        using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
    //        {
    //            await response.Content.CopyToAsync(fs);
    //        }
    //    }

    //    Console.WriteLine("File downloaded successfully!");

    //    else
    //    {
    //        Console.WriteLine("Excel file link not found.");
    //    }
    //}




















//using System;
//using System.Net.Http;
//using System.Net.Http.Headers;
//using System.Threading.Tasks;

//class Program
//{
//    static async Task Main(string[] args)
//    {
//        var initialUrl = "https://www.fhlbdm.com/bundles/js?v=HOpT6eVYAoUWhRtem_2sCgEnEM-j5pbgc4cu_xZalyE1"; // Replace with your URL
//        var downloadUrl = await GetDownloadUrlAsync(initialUrl);
//        var filePath = "downloaded_file.xlsx";

//        using (HttpClient client = new HttpClient())
//        {
//            var response = await client.GetAsync(downloadUrl);
//            response.EnsureSuccessStatusCode();

//            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
//            {
//                await response.Content.CopyToAsync(fs);
//            }
//        }

//        Console.WriteLine("File downloaded successfully!");
//    }

//    static async Task<string> GetDownloadUrlAsync(string url)
//    {
//        using (HttpClient client = new HttpClient())
//        {
//            // Step 1: Send initial request to get the form
//            var initialResponse = await client.GetAsync(url);
//            initialResponse.EnsureSuccessStatusCode();
//            var initialContent = await initialResponse.Content.ReadAsStringAsync();

//            // Step 2: Extract necessary form data (e.g., hidden fields, tokens)
//            var formData = new FormUrlEncodedContent(new[]
//            {
//                new KeyValuePair<string, string>("fileType", "excel"), // Adjust as needed
//                // Add other necessary form fields here
//            });

//            // Step 3: Send form data to initiate the download
//            var request = new HttpRequestMessage(HttpMethod.Post, url)
//            {
//                Content = formData
//            };
//            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

//            var formResponse = await client.SendAsync(request);
//            formResponse.EnsureSuccessStatusCode();
//            var formContent = await formResponse.Content.ReadAsStringAsync();

//            // Step 4: Extract the download link from the response
//            var downloadLink = ExtractDownloadLink(formContent); // Implement this method based on your response structure
//            return downloadLink;
//        }
//    }

//    static string ExtractDownloadLink(string responseContent)
//    {
//        // Implement logic to extract the download link from the response content
//        // This will depend on the structure of the response
//        return "https://example.com/path/to/download/file.xlsx"; // Replace with actual extraction logic
//    }
//}

