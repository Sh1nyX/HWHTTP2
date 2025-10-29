using System;
using RestSharp;
using Newtonsoft.Json.Linq;

class Program
{
	static void Main() //на цьому апі працює безкоштовно тільки євро((((
	{
		string apiKey = "4ef68a160af594e084322520087aeb74"; 
		var client = new RestClient("https://api.exchangeratesapi.io/v1/latest");
		var request = new RestRequest();
		request.AddParameter("access_key", apiKey);
		request.AddParameter("symbols", "USD,UAH,GBP");

		var response = client.Execute(request);

		JObject json = JObject.Parse(response.Content);

		if (json["success"]?.ToString() == "false")
		{
			Console.WriteLine("API Error:");
			Console.WriteLine(json["error"]);
			return;
		}

		var rates = json["rates"];
		double usd = (double)rates["USD"];
		double gbp = (double)rates["GBP"];
		double uah = (double)rates["UAH"];

		Console.WriteLine("Courses as UAH:");
		Console.WriteLine($"1 USD = {uah / usd:0.00} UAH");
		Console.WriteLine($"1 GBP = {uah / gbp:0.00} UAH");
	}
}
