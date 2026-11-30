using Avalonia.Controls.Shapes;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Risa
{
    public class RisaOptions
    {
        private string OptionsDirectory;
        public int MainWindowWidth;
        public int MainWindowHeight;
        public string PreviewPath;
        public string WallpapersPath;
        public string DatabaseConnectionString;
        public double ImageSimilarity;
        public int AIImageSize;
        public float AIThreshold;
        public string AIModelPath;
        public string AISelectedTagsPath;
        public RisaOptions(string OptionsDirectory) {
            if (OperatingSystem.IsWindows())
            {
                if (OptionsDirectory[^1] != '\\')
                {
                    this.OptionsDirectory = OptionsDirectory + "\\";
                }
                else
                {
                    this.OptionsDirectory = OptionsDirectory;
                }
            }
            else
            {
                if (OptionsDirectory[^1] != '/')
                {
                    this.OptionsDirectory = OptionsDirectory + "/";
                }
                else
                {
                    this.OptionsDirectory = OptionsDirectory;
                }
            }
        }
        public void LoadOptions() {
            if(LoadOption(OptionsDirectory + "main_window_width.txt", out int main_window_width))
            {
                MainWindowWidth = main_window_width;
            }
            if (LoadOption(OptionsDirectory + "main_window_height.txt", out int main_window_height))
            {
                MainWindowHeight = main_window_height;
            }
            if (LoadOption(OptionsDirectory + "preview_path.txt", out string preview_path))
            {
                PreviewPath = preview_path;
            }
            if (LoadOption(OptionsDirectory + "wallpapers_path.txt", out string wallpapers_path))
            {
                WallpapersPath = wallpapers_path;
            }
            if (LoadOption(OptionsDirectory + "database_connection_string.txt", out string database_connection_string))
            {
                DatabaseConnectionString = database_connection_string;
            }
            if (LoadOption(OptionsDirectory + "image_similarity.txt", out double image_similarity))
            {
                ImageSimilarity = image_similarity;
            }
            if (LoadOption(OptionsDirectory + "ai_image_size.txt", out int ai_image_size))
            {
                AIImageSize = ai_image_size;
            }
            if (LoadOption(OptionsDirectory + "ai_threshold.txt", out float ai_threshold))
            {
                AIThreshold = ai_threshold;
            }
            if (LoadOption(OptionsDirectory + "ai_model_path.txt", out string ai_model_path))
            {
                AIModelPath = ai_model_path;
            }
            if (LoadOption(OptionsDirectory + "ai_selected_tags_path.txt", out string ai_selected_tags_path))
            {
                AISelectedTagsPath = ai_selected_tags_path;
            }
        }

        public void SaveOptions() {
            SaveOption(OptionsDirectory + "main_window_width.txt", MainWindowWidth);
            SaveOption(OptionsDirectory + "main_window_height.txt", MainWindowHeight);
            SaveOption(OptionsDirectory + "preview_path.txt", PreviewPath);
            SaveOption(OptionsDirectory + "wallpapers_path.txt", WallpapersPath);
            SaveOption(OptionsDirectory + "database_connection_string.txt", DatabaseConnectionString);
            SaveOption(OptionsDirectory + "image_similarity.txt", ImageSimilarity);
            SaveOption(OptionsDirectory + "ai_image_size.txt", AIImageSize);
            SaveOption(OptionsDirectory + "ai_threshold.txt", AIThreshold);
            SaveOption(OptionsDirectory + "ai_model_path.txt", AIModelPath);
            SaveOption(OptionsDirectory + "ai_selected_tags_path.txt", AISelectedTagsPath);
        }
        static bool LoadOption(string Path, out string Result) 
        {
            try
            {
                Result = File.ReadAllText(Path, Encoding.UTF8);
                return true;
            }
            catch {
                Result = String.Empty;
                return false;
            }
        }
        static bool SaveOption(string Path, string Value) 
        {
            try
            {
                File.WriteAllText(Path, Value, Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }
        static bool LoadOption(string Path, out long Result)
        {
            try
            {
                Result = long.Parse(File.ReadAllText(Path, Encoding.UTF8));
                return true;
            }
            catch
            {
                Result = 0;
                return false;
            }
        }
        static bool SaveOption(string Path, long Value)
        {
            try
            {
                File.WriteAllText(Path, Value.ToString(), Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }
        static bool LoadOption(string Path, out int Result)
        {
            try
            {
                Result = int.Parse(File.ReadAllText(Path, Encoding.UTF8));
                return true;
            }
            catch
            {
                Result = 0;
                return false;
            }
        }
        static bool SaveOption(string Path, int Value)
        {
            try
            {
                File.WriteAllText(Path, Value.ToString(), Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }
        static bool LoadOption(string Path, out double Result)
        {
            try
            {
                Result = double.Parse(File.ReadAllText(Path, Encoding.UTF8), CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                Result = 0;
                return false;
            }
        }
        static bool SaveOption(string Path, double Value)
        {
            try
            {
                File.WriteAllText(Path, Value.ToString(), Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }
        static bool LoadOption(string Path, out float Result)
        {
            try
            {
                Result = float.Parse(File.ReadAllText(Path, Encoding.UTF8), CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                Result = 0;
                return false;
            }
        }
        static bool SaveOption(string Path, float Value)
        {
            try
            {
                File.WriteAllText(Path, Value.ToString(), Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }
        static bool LoadOption(string Path, out bool Result)
        {
            try
            {
                Result = bool.Parse(File.ReadAllText(Path, Encoding.UTF8));
                return true;
            }
            catch
            {
                Result = false;
                return false;
            }
        }
        static bool SaveOption(string Path, bool Value)
        {
            try
            {
                File.WriteAllText(Path, Value.ToString(), Encoding.UTF8);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
