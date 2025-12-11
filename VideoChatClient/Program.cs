using System;
using System.Net.Sockets;
using System.Text;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.Structure;
using System.IO;

class Client
{
    static void Main()
    {
        string serverIp = "127.0.0.1";  // Sunucu IP adresi
        int port = 5000;  // Sunucu portu
        TcpClient client = new TcpClient(serverIp, port);
        Console.WriteLine("Sunucuya bağlandı!");

        // Kamera başlatma
        VideoCapture capture = new VideoCapture();  // İlk kamerayı başlat
        while (true)
        {
            // Kamera görüntüsünü al
            Mat frame = capture.QueryFrame();
            if (frame.IsEmpty)
                break;

            // Görüntüyü Bitmap'e dönüştür
            Bitmap bitmap = frame.ToImage<Bgr, byte>().ToBitmap();  // Mat -> Bitmap dönüşümü

            // Bitmap'i byte dizisine çevir
            MemoryStream ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);  // JPEG olarak kaydet
            byte[] imageBytes = ms.ToArray();

            // Görüntüyü sunucuya gönder
            NetworkStream stream = client.GetStream();
            stream.Write(imageBytes, 0, imageBytes.Length);

            // Kamera görüntüsünü gönderdikten sonra biraz bekle
            System.Threading.Thread.Sleep(100);  // 100 ms bekle
        }

        // Bağlantıyı kapat
        client.Close();
    }
}
