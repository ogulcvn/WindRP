using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DiscordRPC;
using DiscordRPC.Logging;
using DiscordRPC.Message;
using DiscordRPC.IO;
using DiscordRPC.Helper;
using DiscordRPC.Exceptions;
using System.Timers;
using DiscordRPC.Events;


namespace WindRP
{


    internal static class RichPresence
    {
        internal static DiscordRpcClient client;

        internal static Secrets secrets = new Secrets()
        {
            JoinSecret = "MTI4NzM0OjFpMmhuZToxMjMxMjM=",
            SpectateSecret = "MTIzNDV8MTIzNDV8MTMyNDU0"
        };

        internal static Timestamps timestamps = new Timestamps()
        {
            Start = DateTime.UtcNow
        };

        internal static void LoadDiscordRPC()
        {
          client = new DiscordRpcClient("742038070060384266");

           /*client.OnPresenceUpdate += (sender, e) =>
            {
                UpdatePresence();
            };*/

            client.Initialize();

            Party party = new Party()
            {
                ID = Secrets.CreateFriendlySecret(new Random())
            };

            client.RegisterUriScheme("742038070060384266");
            client.SetSubscription(EventType.Join | EventType.Spectate | EventType.JoinRequest);

            client.SetPresence(new DiscordRPC.RichPresence()
            {
                Details = "WindRoleplay",
                State = "Role Hazırlanıyor",
                Assets = new Assets()
                {
                    LargeImageKey = "image_large",
                    LargeImageText = "WindRoleplay Launcher",
                    SmallImageKey = "image_small",
                    SmallImageText = "discord.gg/windrp"
                },
                Secrets = secrets,
                Party = party,
                Timestamps = timestamps
            });

            client.OnReady += Client_OnReady;
        }

        private static void Client_OnReady(object sender, DiscordRPC.Message.ReadyMessage args)
        {
            // DISCORDA BAŞARILI ŞEKİLDE BAĞLANDIĞI ZAMAN YAPACAĞI ŞEYLER
        }
    }



}
