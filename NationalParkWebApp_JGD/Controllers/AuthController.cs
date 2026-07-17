using Microsoft.AspNetCore.Mvc;
using NationalParkWebApp_JGD.Models;
using Newtonsoft.Json;
using System.Text;

namespace NationalParkWebApp_JGD.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public AuthController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserLogin userLogin)
        {
            var client = _clientFactory.CreateClient();

            var content = new StringContent(
                JsonConvert.SerializeObject(userLogin),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync(
                "https://localhost:7298/api/user/login",
                content);

            if (response.IsSuccessStatusCode)
            {
                var apiResponse =
                    await response
                    .Content
                    .ReadAsStringAsync();

                var user =
                    JsonConvert
                    .DeserializeObject<User>(
                        apiResponse);

                HttpContext.Session.SetString(
                    "JWToken",
                    user.Token);
                if (userLogin.Username.ToLower() == "varah")
                {
                    return RedirectToAction(
                        "Dashboard",
                        "Admin");
                }

                return RedirectToAction(
                    "Index",
                    "Home");
            }

            return View();
        }
        //Logout() removes the saved JWT token from Session (logs user out) and redirects the user back to the Login page 
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}