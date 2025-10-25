using Microsoft.VisualStudio.TestTools.UnitTesting;
using RestSharp;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace ApiTestingDemo
{
    [TestClass]
    public class DynamicValidationTest
    {
        private readonly RestClient client = new RestClient("https://reqres.in");

        private async Task<RestResponse> SendRequest(string endpoint, Method method, object? body = null)
        {
            var request = new RestRequest(endpoint, method);
            request.AddHeader("Content-Type", "application/json");

            if (body != null)
                request.AddJsonBody(body);

            return await client.ExecuteAsync(request);
        }

        [TestMethod]
        public async Task Dynamic_GET_Validation()
        {
            var response = await SendRequest("/api/users?page=2", Method.Get);
            Assert.AreEqual(System.Net.HttpStatusCode.OK, response.StatusCode, "Expected 200 OK");

            JObject json = JObject.Parse(response.Content);

            // 🔹 Dynamic validation: check if the response has data array and not empty
            Assert.IsTrue(json["data"] is JArray, "Data field is not an array");
            Assert.IsTrue(((JArray)json["data"]).Count > 0, "No users found in response");

            // 🔹 Dynamically validate first user's keys exist
            var firstUser = json["data"][0];
            Assert.IsNotNull(firstUser["id"], "ID key missing");
            Assert.IsNotNull(firstUser["email"], "Email key missing");
            Assert.IsTrue(firstUser["email"].ToString().Contains("@"), "Email format invalid");

            // Print dynamic fields (for learning/debug)
            System.Console.WriteLine($"✅ Dynamic GET Validation Passed for User: {firstUser["email"]}");
        }

        [TestMethod]
        public async Task Dynamic_POST_Validation()
        {
            var newUser = new
            {
                name = "Gowtham",
                job = "QA Tester"
            };

            var response = await SendRequest("/api/users", Method.Post, newUser);
            Assert.AreEqual(System.Net.HttpStatusCode.Created, response.StatusCode, "Expected 201 Created");

            JObject json = JObject.Parse(response.Content);

            // 🔹 Dynamic validation: check if response contains created user fields
            Assert.IsTrue(json.ContainsKey("name"), "Response missing name key");
            Assert.IsTrue(json.ContainsKey("job"), "Response missing job key");
            Assert.IsTrue(json.ContainsKey("id"), "Response missing id key");

            // 🔹 Validate dynamic response content
            Assert.AreEqual(newUser.name, (string)json["name"], "Name mismatch");
            Assert.AreEqual(newUser.job, (string)json["job"], "Job mismatch");

            // 🔹 Log values dynamically
            System.Console.WriteLine($"✅ Dynamic POST Validation Passed → ID: {json["id"]}, Name: {json["name"]}");
        }
    }
}
