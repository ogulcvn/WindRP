using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace WindRP
{
    public interface IWebhook
    {
        string AvatarUrl { get; set; }
        string Content { get; set; }
        List<Models.WebhookModels.Embed> Embeds { get; set; }
        bool IsTTS { get; set; }
        string Username { get; set; }

        bool Equals(object obj);
        int GetHashCode();
        Task<HttpResponseMessage> Send();
        Task<HttpResponseMessage> Send(string content, string username = null, string avatarUrl = null, bool isTTS = false, IEnumerable<Models.WebhookModels.Embed> embeds = null);
    }
}