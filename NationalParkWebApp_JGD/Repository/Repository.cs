using NationalParkWebApp_JGD.Repository.IRepository;
using Newtonsoft.Json;
using System.Collections;
using System.Text;


namespace NationalParkWebApp_JGD.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public Repository(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<bool> CreateAsync(string url, T objToCreate)
        {

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            if (objToCreate != null)
            {
                request.Content = new StringContent(
                    JsonConvert.SerializeObject(objToCreate),
                    Encoding.UTF8,
                    "application/json");

            }
            var client = _httpClientFactory.CreateClient(); // now below response will come
            HttpResponseMessage httpResponse = await client.SendAsync(request);
            //if (httpResponse.StatusCode == System.Net.HttpStatusCode.Created)
            /* return true;*/ // if bool created return true ow return false

            if (httpResponse
                   .IsSuccessStatusCode)
            {
                return true;
            }

            return false;

        }

        public async Task<bool> DeleteAsync(string url, int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, url + "/" + id.ToString());

            var client =
     _httpClientFactory
     .CreateClient();

            HttpResponseMessage
                httpResponse =
                await client.SendAsync(
                    request);

            if (httpResponse
                .IsSuccessStatusCode)
            {
                return true;
            }

            return false;
        }


        public async Task<IEnumerable<T>> GetAllAsync(string url)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
    new System.Net.Http.Headers.AuthenticationHeaderValue(
        "Bearer", _httpContextAccessor.HttpContext.Session.GetString("JWToken"));
            // agr response hai ok hai agr toh data jo aya usko deserialize karengey
            HttpResponseMessage httpResponse = await client.SendAsync(request);
            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)// i ok comes data will be in serial form w=v ve to deserlize it 
            {
                string jsonString = await httpResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<T>>(jsonString);
            }

            return null;
        }




        public async Task<T>
    GetAsync(string url, int id)
        {
            var request =
                new HttpRequestMessage(
                HttpMethod.Get,
                url + "/" + id.ToString());

            var client =
                _httpClientFactory
                .CreateClient();

            HttpResponseMessage
                httpResponse =
                await client
                .SendAsync(request);

            if (httpResponse
                .IsSuccessStatusCode)
            {
                string jsonString =
                    await httpResponse
                    .Content
                    .ReadAsStringAsync();

                return JsonConvert
                    .DeserializeObject<T>(
                        jsonString);
            }

            return null;
        }

        public async Task<bool>
    UpdateAsync(string url, T objToUpdate)
        {
            var request =
                new HttpRequestMessage(
                HttpMethod.Put,
                url);

            if (objToUpdate != null)
            {
                request.Content =
                    new StringContent(
                    JsonConvert.SerializeObject(
                        objToUpdate),
                    Encoding.UTF8,
                    "application/json");
            }

            var client =
                _httpClientFactory
                .CreateClient();

            HttpResponseMessage
                httpResponse =
                await client.SendAsync(
                    request);

            return httpResponse
                .IsSuccessStatusCode;
        }
       
    }
}