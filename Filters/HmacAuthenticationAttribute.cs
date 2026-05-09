using NetFrameworkWebAPI.Infrastructure;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace NetFrameworkWebAPI.Filters
{
    public class HmacAuthenticationAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var hmacKey = ConfigurationManager.AppSettings["HMACKey"];
            var request = actionContext.Request;

            if (!request.Headers.Contains("X-TS")
                || !request.Headers.Contains("X-Token")
                || !request.Headers.Contains("X-HMAC"))
            {
                HandleUnauthorized(actionContext);
                return;
            }

            var reqTimestamp = request.Headers.GetValues("X-TS").First();
            var reqToken = request.Headers.GetValues("X-Token").First();
            var reqHmac = request.Headers.GetValues("X-HMAC").First();

            var success = DateTime.TryParse(reqTimestamp, out DateTime requestDate);
            if (!success
                || Math.Abs((DateTime.UtcNow - requestDate).TotalMinutes) > 5
                || DataStore.HMACRequestExists(reqTimestamp, reqToken))
            {
                HandleUnauthorized(actionContext);
                return;
            }

            var computedHmac = ComputeHmac(reqTimestamp, reqToken, hmacKey);
            if (computedHmac != reqHmac)
            {
                HandleUnauthorized(actionContext);
                return;
            }

            DataStore.AddHMACRequest(reqTimestamp, reqToken);
            var identity = new GenericIdentity("HmacUser");
            var principal = new GenericPrincipal(identity, new[] { "ApiUser" });
            System.Threading.Thread.CurrentPrincipal = principal;

            if (actionContext.RequestContext != null)
            {
                actionContext.RequestContext.Principal = principal;
            }
        }

        private void HandleUnauthorized(HttpActionContext actionContext)
        {
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid HMAC credentials");
        }

        private string ComputeHmac(string dateTime, string token, string secret)
        {
            var data = dateTime + token;
            byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(dataBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}