using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace OpenCV_Data_Compression_RLE
{
    public partial class MainWindow : System.Windows.Window
    {

        private Mat loadedIMG; // mat ist eine klasse aus opencv und steht für matrix, speichert pixeldaten
        private byte[] storedGrayscalePixels; // byte array für die graustufen-pixeldaten

        public MainWindow()
        {
            InitializeComponent();
        }

        // lädt ein bild als graustufenbild und zeigt es an
        private void BTN_LoadImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // dialog zum auswählen der bilddatei
            openFileDialog.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp"; // filtert nur bilddateien 
            openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory; // exe-ordner als startordner fürs bild

            if (openFileDialog.ShowDialog() == true)
            {
                loadedIMG = Cv2.ImRead(openFileDialog.FileName, ImreadModes.Grayscale); // bild als graustufen laden

                imagePreview.Source = loadedIMG.ToWriteableBitmap(); // bild im wpf-image anzeigen

                storedGrayscalePixels = new byte[loadedIMG.Rows * loadedIMG.Cols]; // array für alle pixel
                System.Runtime.InteropServices.Marshal.Copy(loadedIMG.Data, storedGrayscalePixels, 0, storedGrayscalePixels.Length); // pixeldaten aus mat holen

                TB_Info.Text = "Image Loaded: " + loadedIMG.Cols + "x" + loadedIMG.Rows + " pixelsn \n" +
                              "Original Size: " + storedGrayscalePixels.Length + " bytes";
            }
        }

        // komprimiert das geladene bild mit run-length-encoding (rle)
        private void BTN_CompressImage_Click(object sender, RoutedEventArgs e)
        {
            if (storedGrayscalePixels == null)
            {
                TB_Info.Text = "no image found pls choose one first"; // fehler falls kein bild geladen
                return;
            }

            List<(byte value, int count)> compressedDataOrIMG = RunLengthEncode(storedGrayscalePixels); // rle komprimierung

            // komprimierte größe berechnen (1 byte wert + 4 bytes anzahl pro eintrag)
            int compressedSize = compressedDataOrIMG.Count * (sizeof(byte) + sizeof(int));

            // zeigt die ersten 10 rle-einträge als vorschau
            StringBuilder preview = new StringBuilder();
            int previewCount = Math.Min(10, compressedDataOrIMG.Count);
            for (int i = 0; i < previewCount; i++)
            {
                var entry = compressedDataOrIMG[i];
                preview.Append("(" + entry.value + ", " + entry.count + ") ");
            }

            // info text aktualisieren
            TB_Info.Text =
                "Image Loaded: " + loadedIMG.Cols + "x" + loadedIMG.Rows + " pixels\n" +
                "Original Size: " + storedGrayscalePixels.Length + " bytes\n" +
                "Compressed Size: " + compressedSize + " bytes\n" +
                "Compression Ratio: " + ((double)compressedSize / storedGrayscalePixels.Length).ToString("P2") + "\n";

            TB_InfoRLE.Text = "RLE Preview: " + preview.ToString();
        }

        // run-length-encoding für ein byte-array (rle komprimierung)
        private List<(byte value, int count)> RunLengthEncode(byte[] pixelData)
        {
            List<(byte value, int count)> encodedData = new List<(byte value, int count)>();

            if (pixelData.Length == 0)
                return encodedData;

            byte currentValue = pixelData[0];
            int currentCount = 1;

            // durchläuft alle pixel und zählt gleiche werte
            for (int i = 1; i < pixelData.Length; i++)
            {
                if (pixelData[i] == currentValue)
                {
                    currentCount++;
                }
                else
                {
                    encodedData.Add((currentValue, currentCount)); // neue sequenz speichern
                    currentValue = pixelData[i];
                    currentCount = 1;
                }
            }

            encodedData.Add((currentValue, currentCount)); // letzte sequenz hinzufügen

            return encodedData;
        }

    }
}