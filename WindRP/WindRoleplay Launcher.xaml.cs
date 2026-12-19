using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Net;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using Newtonsoft;
using MaterialDesignThemes;
using DiscordRPC;
using DiscordRPC.Logging;
using Microsoft.CSharp;
using System.Timers;
using System.Threading;
using System.Linq.Expressions;
using System.Net.WebSockets;
using System.Data.SqlClient;
using System.Windows.Controls;
using System.Net.Http;
using System.Collections.Specialized;

namespace WindRP
{

    public partial class MainWindow : Window
    {
        private string uri;
        private NameValueCollection pairs;

        public MainWindow()
        {
            InitializeComponent();// uygulamayı başlatır.

            RichPresence.LoadDiscordRPC(); // Discord Rpc çağırır


            lblWebDuyuru.Visibility = Visibility.Hidden; // Form açıldıgında duyurular kısmını gizler
            imgDuyurularCerceve.Visibility = Visibility.Hidden; // Form açıldığında duyurular çercevesini gizler

         //   lblKacKisi.Content = pCount(); // Kaç kişi oldugunu gösterir.
        //    lblSteamisimsonuc.Content = steamusername(); // Steam ismini çeker


            /* Sunucu durumunu belirler*/
            if (GetConnection() == true)
            {
                icoDurum.Foreground = Brushes.DeepSkyBlue;
            }
            else
            {
                icoDurum.Foreground = Brushes.White;
            }

            /* Web siteden duyuru çekme modülü 
            HtmlAgilityPack.HtmlWeb hweb = new HtmlAgilityPack.HtmlWeb();
            HtmlAgilityPack.HtmlDocument hdoc = hweb.Load("https://windrp.000webhostapp.com/");
            foreach (HtmlAgilityPack.HtmlNode item in hdoc.DocumentNode.SelectNodes("//span[@class='duyuruclass']"))
            {
                string duyurularıcek = item.InnerText.ToString();
                lblWebDuyuru.Content = duyurularıcek;
            }
            */
        }




        private void Window_MouseDown(object sender, MouseButtonEventArgs e) // Pencere özelliği
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }


        }

        private async void BtnBaglan_Click(object sender, RoutedEventArgs e) // Baglan butonu
        {
            System.Diagnostics.Process.Start(@"C:\Program Files (x86)\Steam\steam.exe"); // Steam
            System.Diagnostics.Process.Start($"fivem://connect/185.148.242.184:30120"); // fivem
            System.Diagnostics.Process.Start($"ts3server://windrp"); // ts3
        }



        public bool GetConnection() // Aktif deaktif modülü
        {
            try
            {
                using (var client = new WebClient())
                using (client.OpenRead($"http://185.148.242.184:30120/players.json")) //AKTİF DEAKTİF ip port
                    return true;
            }
            catch
            {
                return false;
            }
        }


        public int pCount() // Kaç kişi modülü
        {
            try
          {
            using (WebClient wc = new WebClient())
             {
                string json = wc.DownloadString($"http://185.148.242.184:30120/players.json"); // Kişi sayısı ip port
                int player = json.Length - json.Replace("{", "").Length;
                return player;
             }
          } 
           catch (Exception)
            {
                return 0;

            }
        }




        private void btnKapat_Click(object sender, RoutedEventArgs e) // Kapatma butonu
        {
            this.Close();
        }

        private void WindRoleplay_Launcher_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            fivemiKapat(); // fivemi kapatır
            teamspeakKapat(); // team speak kapatır
        }


        public void fivemiKapat() // fivem kapat modülü
        {
            foreach (Process process in Process.GetProcessesByName("FiveM"))
                process.Kill();
        }
        public void teamspeakKapat() // ts kapat modülü
        {
            foreach (Process process in Process.GetProcessesByName("ts3client_win64"))
                process.Kill();
        }

      /*  public string steamusername() // Steam kullanıcı adını çekme modülü
        {
           return Registry.CurrentUser.OpenSubKey("Software").OpenSubKey("Valve").OpenSubKey("Steam").GetValue("LastGameNameUsed").ToString() ?? "";
        }*/

        private async void btnGuncelle_Click(object sender, RoutedEventArgs e) // Güncelleme butonu
        {
       //     lblKacKisi.Content = pCount(); // kişi saysını günceller


           // lblSteamisimsonuc.Content = steamusername(); // Steam ismini günceller


            /* Sunucu durumunu günceller*/
            if (GetConnection() == true)
            {
                icoDurum.Foreground = Brushes.DeepSkyBlue;
            }
            else
            {
                icoDurum.Foreground = Brushes.White;
            }

        }


        private void lblmenuAnasayfa_Click(object sender, RoutedEventArgs e) // Kapatma butonu
        {
            this.Close();
        }

        private void btnDuyurular_Click(object sender, RoutedEventArgs e)
        {
            // Butonlar
            btnDuyurular.Foreground = Brushes.RoyalBlue;
            btnAnasaya.Foreground = Brushes.White;

            // Resim ve diğer yazılar
            imgWindrphosgeldiniz.Visibility = Visibility.Collapsed;
            imgDuyurularCerceve.Visibility = Visibility.Visible;
            lblWebDuyuru.Visibility = Visibility.Visible;
            lblSteamisim.Visibility = Visibility.Collapsed;
            lblSteamisimsonuc.Visibility = Visibility.Collapsed;
            btnBaglan.Visibility = Visibility.Collapsed;
        }

        private void btnAnasaya_Click(object sender, RoutedEventArgs e)
        {
            // Butonlar
            btnDuyurular.Foreground = Brushes.White;
            btnAnasaya.Foreground = Brushes.RoyalBlue;

            // Resim ve diğer yazılar
            imgWindrphosgeldiniz.Visibility = Visibility.Visible;
            imgDuyurularCerceve.Visibility = Visibility.Hidden;
            lblWebDuyuru.Visibility = Visibility.Collapsed;
            lblSteamisim.Visibility = Visibility.Visible;
            lblSteamisimsonuc.Visibility = Visibility.Visible;
            btnBaglan.Visibility = Visibility.Visible;
        }


    }
}
