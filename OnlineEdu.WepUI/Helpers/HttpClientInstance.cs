
namespace OnlineEdu.WepUI.Helpers
{
	public static class HttpClientInstance
	{
		internal static HttpClient CreateClient()
		{
			HttpClient client = new HttpClient();

			client.BaseAddress = new Uri("https://localhost:7094/api/");

			return client;
		}

		internal static HttpClient CretaeClient()
		{
			throw new NotImplementedException();
		}
	}
}
