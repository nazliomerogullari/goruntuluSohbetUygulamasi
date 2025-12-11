using System;
using System.Net;
using System.Net.Sockets;
using Emgu.CV;
using Emgu.CV.Structure;
using System.IO;

class Server
{
    static void Main()
    {
        int port = 5000;  // Sunucunun dinleyeceği port
        IPAddress ipAddress = IPAddress.Any;  // Herhangi bir IP adresinden bağlantıyı kabul et
        TcpListener server = new TcpListener(ipAddress, port);
        server.Start();

        Console.WriteLine("Sunucu başlatıldı, istemci bekleniyor...");

        TcpClient client = server.AcceptTcpClient();  // İstemci bağlantısını kabul et
        Console.WriteLine("İstemci bağlandı!");

        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024 * 1024];  // 1 MB'lık bir buffer (görüntü büyüklüğüne göre ayarlanabilir)

        while (true)
        {
            int bytesRead = stream.Read(buffer, 0, buffer.Length);  // Veriyi oku
            if (bytesRead == 0)
                break;

            // Alınan veriyi görüntüye dönüştür
            MemoryStream ms = new MemoryStream(buffer, 0, bytesRead);
            Image<Bgr, byte> image = new Image<Bgr, byte>(new Bitmap(ms));

            // Görüntüyü ekranda göster
            Console.Clear();
            Console.WriteLine("Yeni görüntü alındı, ekrana basılıyor...");
            CvInvoke.Imshow("Görüntü", image);  // Ekranda görüntüyü göster

            // Yeni bir görüntü göstermek için biraz bekleyelim
            CvInvoke.WaitKey(1);  // 1 ms bekle
        }

        // Bağlantıyı kapat
        client.Close();
        server.Stop();
    }
}
