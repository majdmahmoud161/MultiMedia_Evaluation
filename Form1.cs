
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        Image<Bgr, byte> originalImage;
        Image<Bgr, byte> modifiedImage;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Read path of image and open it with Imshow ; 
            //Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            //CvInvoke.Imshow("My Image", img);





            //طريقة تعديل الصورة عن طريق المرور عالبكسلات بكسل بكسل 

            // //هادا السطر بيدل انو تم تحويل الصورة من جي بي جي الى مصفوفة ثلاثية الابعاد 
            // Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");

            // //هدول بيعبرو عن نقطة وحدة  الاندكس تبعا 50 ب 50 ولوناها بالازرق
            ////هاد بيدل ع نقطة وحدة عطينها لون 
            // img.Data[50, 50, 0] = 255;   // Blue
            // img.Data[50, 50, 1] = 0;   // Green
            // img.Data[50, 50, 2] = 0; // Red 


            // //بهي الحلقة بتعبر عن المساحة يعني بدل ما نروح ع نقطة بسكل وحدة ولوناها 
            // //لاء رحنا لونا مساحة بكسلات كاملة واسندنالا لون معين 
            // //يعني ل حلقة فور مرينا على عدة بكسلات ولوناها 
            // for (int i = 100; i < 150; i++) // الأسطر (Y)
            // {
            //     for (int j = 100; j < 150; j++) // الأعمدة (X)
            //     {
            //         img.Data[i, j, 0] = 255;   // Blue
            //         img.Data[i, j, 1] = 0;   // Green
            //         img.Data[i, j, 2] = 0; // Red
            //     }
            // }
            ////عرض الصورة الناتجة على البيكتشر بوكس
            // pictureBox1.Image = img.ToBitmap<Bgr, byte>();





            //طريقة تعديل الصورة عن طريق تقسيم الصورة الى 3 مصفوفات كل وحدة بتدل ع لون معين 

            // Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");

            // //بدلا من المرور عكل البكسلات ب حلقة فور وضرر للمعالج 
            // //نقوم ب تقسيم الصورة الى 3 مصفوفات كل مصفوفة بتدل ع لون معين 
            // var channels = img.Split(); // سيعطيك مصفوفة فيها [0] أزرق، [1] أخضر، [2] أحمر

            ////عطي لون ازرق قيمتو 255
            // channels[0].SetValue(255);

            // //رجاع دموج القنوات مرة اخرى بالصورة 
            // Image<Bgr, byte> resultImg = new Image<Bgr, byte>(channels);

            // // 5. العرض
            // pictureBox1.Image = resultImg.ToBitmap<Bgr, byte>();










            //    //طريقة التعديل عن طريق اللوك بيتس
            //    Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            //    //تحويل بيانات الصورة الى مصفوفة احادية وهي اسرع طريقة للوصول الى الذاكرة
            //    byte[] rawData = img.Bytes;
            //    //حلقة فور بتبلش من 0 اذا بدنا نعدل عالازرق ,  من 1 اذا بدنا نعدل عالاخضر , ومن 2 اذا بدنا نعدل عالاحمر 
            //    //ومنمشي 3 خطوات كل مرة لانو كل بكسل هوي 3 الوان اي 3 بايتات
            //    for (int i = 1; i < rawData.Length; i += 3)
            //    {
            //        // إعطاء القناة الحمراء أقصى قيمة (255) لتبدو الصورة مائلة للاحمرار
            //        rawData[i] = 255;
            //    }

            //    // إعادة المصفوفة المعدلة إلى الصورة (هذا هو "فك القفل" وتحديث البيانات)
            //    img.Bytes = rawData;

            //    // عرض النتيجة النهائية
            //    pictureBox1.Image = img.ToBitmap<Bgr, byte>();




            //    //// لفتح الصورة بالبرنامج الافتراضي تبع ويندوز
            //    Process.Start(new ProcessStartInfo(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg") { UseShellExecute = true });


            //lecture three

            //Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            //int width = img.Width;            // العرض
            //int height = img.Height;          // الارتفاع
            //var dataType = img.Convert<Bgr, byte>();
            //string info = $"Width: {width}\n" +
            //      $"Height: {height}\n" +
            //      $"Data Type: {typeof(byte).Name} (8-bit unsigned)";

            //MessageBox.Show(info, "Image Information");











            //Image<Bgr, byte> colorImg = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            ////تحويل الصورة الى لون رمادي
            //Image<Gray, byte> grayImg = colorImg.Convert<Gray, byte>();
            ////عرض الصورة بالبوكس
            //pictureBox1.Image = grayImg.ToBitmap();
            ////كود لحفظ الصورة بالجهاز 
            //grayImg.Save(@"C:\Users\ASUS\OneDrive\Pictures\gray_result.jpg");







            //Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            ////مسارات الصور بالانواع الثلاثة
            //string pathBmp = @"C:\Users\ASUS\OneDrive\Pictures\test_save.bmp";
            //string pathJpg = @"C:\Users\ASUS\OneDrive\Pictures\test_save.jpg";
            //string pathPng = @"C:\Users\ASUS\OneDrive\Pictures\test_save.png";
            ////حفظ الصور فعليا بالهارد كرمال نعرف حجمن
            //img.Save(pathBmp);
            //img.Save(pathJpg);
            //img.Save(pathPng);
            ////استدعاء الصور و معرفة الحجم اللي استهلكوه من الهارد عن طريق تابع الفايل انفو
            //long sizeBmp = new System.IO.FileInfo(pathBmp).Length / 1024;
            //long sizeJpg = new System.IO.FileInfo(pathJpg).Length / 1024;
            //long sizePng = new System.IO.FileInfo(pathPng).Length / 1024;
            ////هاد متل اوبجكت للطباعة بياخد القيم 
            //string report = $"BMP Size: {sizeBmp} KB (No Compression)\n" +
            //        $"JPG Size: {sizeJpg} KB (Lossy Compression)\n" +
            //        $"PNG Size: {sizePng} KB (Lossless Compression)";
            ////عرض القيم ب رسالة متل واجهة صغيرة
            //MessageBox.Show(report, "File Format Comparison");











            //Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            //string bmpPath = @"C:\Users\ASUS\OneDrive\Pictures\original.bmp";
            //img.Save(bmpPath);
            //long originalSize = new System.IO.FileInfo(bmpPath).Length;

            //// 2. مصفوفة الجودات المطلوبة في التمرين (Quality Values)
            //int[] qualities = { 50, 25, 15, 5, 0 };
            //string report = "Quality vs Compression Ratio:\n\n";

            //foreach (int q in qualities)
            //{
            //    string jpgPath = $@"C:\Users\ASUS\OneDrive\Pictures\test_q{q}.jpg";

            //    // ضبط جودة الحفظ في Emgu CV / OpenCV
            //    // القيمة 1 تعني Encode Quality و q هي القيمة من 0 لـ 100
            //    KeyValuePair<Emgu.CV.CvEnum.ImwriteFlags, int>[] parameters = new KeyValuePair<Emgu.CV.CvEnum.ImwriteFlags, int>[]
            //    {
            //new KeyValuePair<Emgu.CV.CvEnum.ImwriteFlags, int>(Emgu.CV.CvEnum.ImwriteFlags.JpegQuality, q)
            //    };

            //    // حفظ الصورة بالجودة المحددة
            //    CvInvoke.Imwrite(jpgPath, img, parameters);

            //    // 3. حساب الحجم الجديد ونسبة الضغط (CR)
            //    long compressedSize = new System.IO.FileInfo(jpgPath).Length;
            //    double compressionRatio = (double)originalSize / compressedSize;

            //    report += $"Quality: {q} => CR: {compressionRatio:F2}\n";
            //}

            //// 4. عرض النتائج
            //MessageBox.Show(report, "Compression Analysis (Ex II - Page 10)");






            //converting image RGB to Binary ! 
            //Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");

            //Mat grayscaleImage = new Mat();
            //CvInvoke.CvtColor(img, grayscaleImage,
            //ColorConversion.Bgr2Gray);
            //// Convert the grayscale image to a binary
            //Mat binaryImage = new Mat();
            //CvInvoke.Threshold(grayscaleImage, binaryImage, 127, 255,
            //ThresholdType.Binary);
            //pictureBox1.Image = img.ToBitmap<Bgr, byte>();

            //CvInvoke.Imshow("Binary Image", binaryImage);





            //Converting RGB to Grey-Scale Image
            //Image<Bgr, byte> img = new Image<Bgr, byte>(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            //Mat grayscaleImage = new Mat();
            //CvInvoke.CvtColor(img, grayscaleImage,
            //ColorConversion.Bgr2Gray);
            //CvInvoke.Imshow("Gray Image", grayscaleImage);
            //CvInvoke.WaitKey(0);





            //Bitmap indexedImage = new Bitmap(@"C:\Users\ASUS\OneDrive\Pictures\test.jpg");
            //ColorPalette colorPalette = indexedImage.Palette;
            //int sampleIndex = 5; // Sample index
            //Color sampleColor = colorPalette.Entries[sampleIndex];

            //Console.WriteLine($"Color at index {sampleIndex}:R ={ sampleColor.R}, G ={ sampleColor.G}, B ={ sampleColor.B}");


            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Images|*.jpg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    originalImage = new Image<Bgr, byte>(filePath);
                    modifiedImage = originalImage.Clone();

                    pictureBox1.Image = originalImage.ToBitmap();
                }
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            
            Bitmap image = new Bitmap(pictureBox1.Image);
            int trackbar = trackBar1.Value;
           
            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    Color color = image.GetPixel(x, y);

                    int red = trackbar * (color.R - 128) + 128;
                    int green = trackbar * (color.G - 128) + 128;
                    int blue = trackbar * (color.B - 128) + 128;

                    red = Math.Max(0, Math.Min(255, red));
                    green = Math.Max(0, Math.Min(255, green));
                    blue = Math.Max(0, Math.Min(255, blue));

                    image.SetPixel(x, y, Color.FromArgb(red, green, blue));
                }
            }

            pictureBox1.Image = image;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {




            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    modifiedImage.ToBitmap().Save(saveFileDialog.FileName);
                    Console.WriteLine("hellow ");
                    Console.WriteLine("hellow in second Console");

                    Console.WriteLine("new commit in branch main");

                    Console.WriteLine("New Branch Test added and we are in branch test");

                     

                }
            }
        }
    }
}