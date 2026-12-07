/* Copyright © Macsim Belous 2012 */
/* This file is part of Erza.

    Foobar is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    Foobar is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with Foobar.  If not, see <https://www.gnu.org/licenses/>.*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Data.SQLite;
using System.IO;
using ErzaLib2;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Manina.Windows.Forms;
using AutocompleteMenuNS;
using System.Security.Policy;
using Shipwreck.Phash;
using System.Reflection;
using System.Diagnostics;
using ImageMagick;
using ImageMagick.Factories;

namespace Ange
{
    public partial class Form1 : Form
    {
        private const int PreviewWidth = 300;
        private const int PreviewHeight = 225;
        //public static SQLiteConnection Previews;
        public static string PreviewPath = Properties.Settings.Default.PreviewPath;
        public static SQLiteConnection Erza;
        //SolidBrush brush;
        private CustomAdaptor adaptor;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //Form1.Erza = new SQLiteConnection("data source="+ Application.StartupPath + "\\Erza.sqlite");
            Form1.Erza = new SQLiteConnection(Properties.Settings.Default.Erza);
            Form1.Erza.Open();
            //this.Previews = new SQLiteConnection("data source=" + Application.StartupPath + "\\Previews.sqlite");
            //this.Previews = new SQLiteConnection("data source=C:\\utils\\data\\Previews.sqlite");
            //Form1.Previews = new SQLiteConnection(Properties.Settings.Default.Previews);
            //Form1.Previews.Open();
            //this.brush = new SolidBrush(Color.Orange);
            adaptor = new CustomAdaptor();
            //this.imageListView2.ThumbnailSize = new Size(300, 225);
            //Загружвем список тегов
            autocompleteMenu1.MaximumSize = new System.Drawing.Size(350, 200);
            var columnWidth = new int[] { 250, 100 };
            //List<string> tags = new List<string>();
            using (SQLiteCommand command = new SQLiteCommand(Erza))
            {
                command.CommandText = "SELECT tag, count FROM tags WHERE count > 0 ORDER BY tag ASC";
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string tag = reader.GetString(0);
                        if (String.IsNullOrEmpty(tag))
                        {
                            continue;
                        }
                        if (String.IsNullOrWhiteSpace(tag))
                        {
                            continue;
                        }
                        if (tag.IndexOf('\n') >= 0)
                        {
                            continue;
                        }
                        if (tag.IndexOf(' ') >= 0)
                        {
                            continue;
                        }
                        if (tag.IndexOf('\t') >= 0)
                        {
                            continue;
                        }
                        if (tag.IndexOf('\r') >= 0)
                        {
                            continue;
                        }
                        if (tag.IndexOf((char)12288) >= 0)
                        {
                            continue;
                        }
                        //tags.Add(reader.GetString(0));
                        //tags.Add(tag);
                        autocompleteMenu1.AddItem(new MulticolumnAutocompleteItem(new[] { tag, reader.GetInt64(1).ToString() }, tag) { ColumnWidth = columnWidth });
                    }
                }
            }
            this.option_comboBox.SelectedIndex = 0;
            this.DoubleBuffered = true;
            this.Size = Properties.Settings.Default.SizeWindow;
            this.Location = Properties.Settings.Default.LocationWindow;
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Form1.Previews.Close();
            //Form1.Erza.Close();
            Properties.Settings.Default.SizeWindow = this.Size;
            Properties.Settings.Default.LocationWindow = this.Location;
            Properties.Settings.Default.Save();
            //this.brush.Dispose();
        }
        private void view_fullscreen_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                imageListView2.SuspendLayout();
                int index = this.imageListView2.SelectedItems[0].Index;
                FullScreenForm form = new FullScreenForm();
                form.Result = new List<ImageInfoAnge>();
                foreach (ImageListViewItem item in this.imageListView2.Items)
                {
                    form.Result.Add((ImageInfoAnge)item.VirtualItemKey);
                }
                form.Index = index;
                form.ShowDialog();
                if (form.ResultChanged)
                {
                    imageListView2.Items.Clear();
                    foreach (ImageInfoAnge img in form.Result)
                    {
                        imageListView2.Items.Add(img, img.Hash, adaptor);
                    }
                }
                //this.imageListView2.Items[form.Index].Selected = true;
                imageListView2.ResumeLayout();
                this.imageListView2.EnsureVisible(form.Index);
            }
        }
        private void slideshowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SlideShowForm form = new SlideShowForm();
            form.Result = new List<ImageInfoAnge>();
            foreach (ImageListViewItem item in this.imageListView2.Items)
            {
                form.Result.Add((ImageInfoAnge)item.VirtualItemKey);
            }
            form.Index = this.imageListView2.SelectedItems[0].Index;
            form.ShowDialog();
        }
        private void copytowallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
                {
                    ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                    string dest_path = "E:\\Wallpapers\\" + Path.GetFileName(img.FilePath);
                    try
                    {
                        if (File.Exists(dest_path))
                        {
                            if (MessageBox.Show("Целевой фаил уже сушествует, перезаписать?", "Предупреждение!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                            {
                                File.Delete(dest_path);
                                File.Copy(img.FilePath, dest_path);
                            }
                        }
                        else
                        {
                            File.Copy(img.FilePath, dest_path);
                        }
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteImage();
            this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
        }
        private void imageListView2_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    ViewImageInWindow();
                    break;
                case Keys.Home:
                    this.imageListView2.EnsureVisible(0);
                    break;
                case Keys.End:
                    this.imageListView2.EnsureVisible(this.imageListView2.Items.Count);
                    break;
            }
        }
        private void copyhashToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                Clipboard.SetText(((ImageInfoAnge)this.imageListView2.SelectedItems[0].VirtualItemKey).Hash);
            }
        }
        private void copytodirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                {
                    foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
                    {
                        ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                        string dest_path = this.folderBrowserDialog1.SelectedPath + "\\" + Path.GetFileName(img.FilePath);
                        try
                        {
                            if (File.Exists(dest_path))
                            {
                                if (MessageBox.Show("Целевой фаил уже сушествует, перезаписать?", "Предупреждение!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                                {
                                    File.Delete(dest_path);
                                    File.Copy(img.FilePath, dest_path);
                                }
                            }
                            else
                            {
                                File.Copy(img.FilePath, dest_path);
                            }
                        }
                        catch (IOException ex)
                        {
                            MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void DeleteImage()
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                int index = imageListView2.SelectedItems[0].Index;
                if (MessageBox.Show("Удалить выбранные(" + this.imageListView2.SelectedItems.Count.ToString() + ") изображения?", "Предупреждение!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    RemoveImages();
                }
                index = index - 1;
                if(index < 0) index = 0;
                if(imageListView2.Items.Count > 0) imageListView2.EnsureVisible(index);
            }
        }
        private void RemoveImages()
        {
            imageListView2.SuspendLayout();
            List<ImageListViewItem> selitems = new List<ImageListViewItem>();
            foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
            {
                selitems.Add(item);
                ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                ErzaDB.DeleteImage(img.ImageID, Erza);
                RecybleBin.Send(img.FilePath);
            }
            foreach (ImageListViewItem item in selitems)
            {
                this.imageListView2.Items.Remove(item);
            }
            this.imageListView2.ClearSelection();
            imageListView2.ResumeLayout();
            //this.imageListView2.Refresh();
        }
        private void openOuterSoftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                ImageInfoAnge img = (ImageInfoAnge)this.imageListView2.SelectedItems[0].VirtualItemKey;
                //System.Diagnostics.Process.Start(img.FilePath);
                Process.Start(new ProcessStartInfo(img.FilePath) { UseShellExecute = true });
            }

        }
        private void MoveAllToDirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                foreach (ImageListViewItem item in this.imageListView2.Items)
                {
                    ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                    File.Move(img.FilePath, this.folderBrowserDialog1.SelectedPath + "\\" + Path.GetFileName(img.FilePath));
                }
            }
        }
        private void copyAllToDirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                foreach (ImageListViewItem item in this.imageListView2.Items)
                {
                    ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                    File.Copy(img.FilePath, this.folderBrowserDialog1.SelectedPath + "\\" + Path.GetFileName(img.FilePath));
                }
            }
        }
        private void view_in_window_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewImageInWindow();
        }
        private void ViewImageInWindow()
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                int index = this.imageListView2.SelectedItems[0].Index;
                ViewImageForm form = new ViewImageForm();
                form.Result = new List<ImageInfoAnge>();
                foreach (ImageListViewItem item in this.imageListView2.Items)
                {
                    form.Result.Add((ImageInfoAnge)item.VirtualItemKey);
                }
                form.Index = index;
                form.Erza = Form1.Erza;
                form.ShowDialog();
                if (form.SelectedTags != null && form.SelectedTags.Count > 0)
                {
                    //this.textBox1.Text = form.SelectedTag;
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < form.SelectedTags.Count; i++)
                    {
                        if (i == 0)
                        {
                            sb.Append(form.SelectedTags[i]);
                        }
                        else
                        {
                            sb.Append(' ');
                            sb.Append(form.SelectedTags[i]);
                        }
                    }
                    this.tags_textBox.Text = sb.ToString();
                    this.search_button.PerformClick();
                }
                else
                {
                    if (form.ResultChanged)
                    {
                        imageListView2.SuspendLayout();
                        imageListView2.Items.Clear();
                        foreach (ImageInfoAnge img in form.Result)
                        {
                            imageListView2.Items.Add(img, img.Hash, adaptor);
                        }
                        imageListView2.ResumeLayout();
                        this.imageListView2.Refresh();
                    }
                    //this.imageListView2.Items[form.Index].Selected = true;
                    //this.imageListView2.Items[form.Index].Update();
                    //this.imageListView2.Items.FocusedItem = this.imageListView2.Items[form.Index];
                    if (this.imageListView2.SelectedItems.Count > 0)
                    {
                        this.imageListView2.SelectedItems[0].Update();
                    }
                    this.imageListView2.EnsureVisible(form.Index);
                }
            }
        }
        private void recreate_preview_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                ImageCodecInfo jpgEncoder = GetEncoder(ImageFormat.Jpeg);
                EncoderParameters myEncoderParameters = new EncoderParameters(1);
                EncoderParameter myEncoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 80L);
                myEncoderParameters.Param[0] = myEncoderParameter;
                foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
                {
                    ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                    using (Bitmap preview = CreateThumbnail(img.FilePath, PreviewWidth, PreviewHeight))
                    {
                        if (preview != null)
                        {
                            string dest_file = PreviewPath + "\\" + img.Hash[0] + "\\" + img.Hash[1] + "\\" + img.Hash + ".jpg";
                            Directory.CreateDirectory(PreviewPath + "\\" + img.Hash[0] + "\\" + img.Hash[1]);
                            using (FileStream bw = new FileStream(dest_file, FileMode.Create))
                            {
                                preview.Save(bw, jpgEncoder, myEncoderParameters);
                                bw.Close();
                            }
                            item.Update();
                        }
                        else
                        {
                            MessageBox.Show(img.FilePath + " Ошибка!");
                        }
                    }
                }
            }
        }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Ожидание>")]
        public Bitmap CreateThumbnail(string lcFilename, int lnWidth, int lnHeight)
        {
            System.Drawing.Bitmap bmpOut;
            try
            {
                Bitmap loBMP;
                if (Path.GetExtension(lcFilename).ToLower() == ".webp" || Path.GetExtension(lcFilename).ToLower() == ".avif")
                {
                    using (var magickImage = new MagickImage(lcFilename))
                    {
                        loBMP = magickImage.ToBitmap();
                    }
                }
                else
                {
                    loBMP = new Bitmap(lcFilename);
                }

                ImageFormat loFormat = loBMP.RawFormat;

                //decimal lnRatio;
                int lnNewWidth = 0;
                int lnNewHeight = 0;

                //*** If the image is smaller than a thumbnail just return it
                if (loBMP.Width < lnWidth && loBMP.Height < lnHeight)
                    return loBMP;

                float temp = (float)loBMP.Width / (float)lnWidth;
                if ((int)((float)loBMP.Height / temp) > lnHeight)
                {
                    temp = (float)loBMP.Height / (float)lnHeight;
                    lnNewWidth = (int)((float)loBMP.Width / temp);
                    lnNewHeight = lnHeight;
                }
                else
                {
                    lnNewWidth = lnWidth;
                    lnNewHeight = (int)((float)loBMP.Height / temp);
                }
                /*if (loBMP.Width > loBMP.Height)
                {
                    lnRatio = (decimal)lnWidth / loBMP.Width;
                    lnNewWidth = lnWidth;
                    decimal lnTemp = loBMP.Height * lnRatio;
                    lnNewHeight = (int)lnTemp;
                }
                else
                {
                    lnRatio = (decimal)lnHeight / loBMP.Height;
                    lnNewHeight = lnHeight;
                    decimal lnTemp = loBMP.Width * lnRatio;
                    lnNewWidth = (int)lnTemp;
                }*/
                bmpOut = new Bitmap(lnNewWidth, lnNewHeight);
                Graphics g = Graphics.FromImage(bmpOut);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.FillRectangle(Brushes.White, 0, 0, lnNewWidth, lnNewHeight);
                g.DrawImage(loBMP, 0, 0, lnNewWidth, lnNewHeight);

                loBMP.Dispose();
            }
            catch
            {
                return null;
            }

            return bmpOut;
        }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Ожидание>")]
        public ImageCodecInfo GetEncoder(ImageFormat format)
        {

            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }
        private bool SelectIsTags()
        {
            if (this.option_comboBox.Text == "Теги")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool SelectIsTagsOr()
        {
            if (this.option_comboBox.Text == "Теги ИЛИ")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool SelectIsPartTag()
        {
            if (this.option_comboBox.Text == "Часть тега")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool SelectIsMD5()
        {
            if (this.option_comboBox.Text == "MD5")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool SelectIsRatioWnH()
        {
            if (this.option_comboBox.Text == "Соотношение ширины и высоты")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool SelectIsSQL()
        {
            if (this.option_comboBox.Text == "SQL")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #region Custom Item Adaptor
        private class CustomAdaptor : ImageListView.ImageListViewItemAdaptor
        {
            public override Image GetThumbnail(object key, Size size, UseEmbeddedThumbnails useEmbeddedThumbnails, bool useExifOrientation)
            {
                ImageInfoAnge img = (ImageInfoAnge)key;
                //return GetPreview(img.Hash);
                Image prev = null;
                try
                {
                    prev = Image.FromFile(PreviewPath + "\\" + img.Hash[0] + "\\" + img.Hash[1] + "\\" + img.Hash + ".jpg");
                }
                catch (Exception)
                {
                    prev = null;
                }
                return prev;
            }
            public override string GetUniqueIdentifier(object key, Size size, UseEmbeddedThumbnails useEmbeddedThumbnails, bool useExifOrientation)
            {
                ImageInfoAnge img = (ImageInfoAnge)key;
                return img.Hash;
            }
            public override string GetSourceImage(object key)
            {
                ImageInfoAnge img = (ImageInfoAnge)key;
                return img.FilePath;
            }
            /// <summary>
            /// Returns the details for the given item.
            /// </summary>
            /// <param name="key">Item key.</param>
            /// <returns>An array of tuples containing item details or null if an error occurs.</returns>
            public override Utility.Tuple<ColumnType, string, object>[] GetDetails(object key)
            {
                ImageInfoAnge img = (ImageInfoAnge)key;
                List<Utility.Tuple<ColumnType, string, object>> details = new List<Utility.Tuple<ColumnType, string, object>>();
                // Get file info
                //details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.DateCreated, string.Empty, string.Empty));
                //details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.DateAccessed, string.Empty, string.Empty));
                //details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.DateModified, string.Empty, string.Empty));
                //details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.FileSize, string.Empty, string.Empty));
                //details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.FilePath, string.Empty, string.Empty));
                //details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.FolderName, string.Empty, string.Empty));
                try
                {
                    List<TagInfo> tag_list = ErzaDB.GetTagsByImageID(img.ImageID, Erza);
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < tag_list.Count; i++)
                    {
                        img.Tags.Add(tag_list[i].Tag);
                        if (i == 0)
                        {
                            sb.Append(tag_list[i].Tag);
                        }
                        else
                        {
                            sb.Append(' ');
                            sb.Append(tag_list[i].Tag);
                        }
                    }
                    details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.UserComment, string.Empty, sb.ToString()));
                }
                catch (Exception)
                {
                    details.Add(new Utility.Tuple<ColumnType, string, object>(ColumnType.UserComment, string.Empty, string.Empty));
                }
                return details.ToArray();
            }
            public override void Dispose()
            {
                ;
            }
        }
        #endregion
        private void imageListView2_ItemDoubleClick(object sender, ItemClickEventArgs e)
        {
            ViewImageInWindow();
        }
        private void slide_show_button_Click(object sender, EventArgs e)
        {
            SlideShowForm form = new SlideShowForm();
            form.Result = new List<ImageInfoAnge>();
            foreach (ImageListViewItem item in this.imageListView2.Items)
            {
                form.Result.Add((ImageInfoAnge)item.VirtualItemKey);
            }
            form.Index = 0;
            if (MessageBox.Show("Выводить слайды в случайном порядке?", "Слайдшоу", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
            {
                form.RandomShow = true;
            }
            else
            {
                form.RandomShow = false;
            }
            form.ShowDialog();
        }
        private void search_button_Click(object sender, EventArgs e)
        {
            if (this.tags_textBox.Text.Length == 0)
            {
                imageListView2.SuspendLayout();
                imageListView2.Items.Clear();
                List<ImageInfo> Result = ErzaDB.GetAllImages(false, Form1.Erza);
                foreach (ImageInfo img in Result)
                {
                    imageListView2.Items.Add(new ImageInfoAnge(img.ImageID, img.Hash, img.Deleted, img.Favorited, img.FilePath, img.PHash, img.Width, img.Height, img.TagIDs), img.Hash, adaptor);
                }
                imageListView2.ResumeLayout();
                imageListView2.EnsureVisible(0);
                this.toolStripStatusLabel1.Text = "Изображений найдено: " + Result.Count.ToString();
                return;
            }
            if (SelectIsTags())
            {
                string[] temp = this.tags_textBox.Text.Split(' ');
                List<string> tags = new List<string>();
                foreach (string tag in temp)
                {
                    if (!String.IsNullOrEmpty(tag))
                    {
                        tags.Add(tag);
                    }
                }
                imageListView2.SuspendLayout();
                imageListView2.Items.Clear();
                if (tags.Count > 1)
                {
                    List<ImageInfo> Result = ErzaDB.GetImagesByTags(new List<string>(tags), false, Form1.Erza);
                    foreach (ImageInfo img in Result)
                    {
                        imageListView2.Items.Add(new ImageInfoAnge(img.ImageID, img.Hash, img.Deleted, img.Favorited, img.FilePath, img.PHash, img.Width, img.Height, img.TagIDs), img.Hash, adaptor);
                    }
                }
                else
                {
                    List<ImageInfo> Result;
                    if (tags.Count == 1)
                    {
                        Result = ErzaDB.GetImagesByTag(tags[0], Form1.Erza);
                    }
                    else
                    {
                        Result = ErzaDB.GetAllImages(false, Form1.Erza);
                    }
                    foreach (ImageInfo img in Result)
                    {
                        imageListView2.Items.Add(new ImageInfoAnge(img.ImageID, img.Hash, img.Deleted, img.Favorited, img.FilePath, img.PHash, img.Width, img.Height, img.TagIDs), img.Hash, adaptor);
                    }
                }
                imageListView2.ResumeLayout();
                imageListView2.EnsureVisible(0);
                this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                return;
            }
            if (SelectIsTagsOr())
            {
                string[] temp = this.tags_textBox.Text.Split(' ');
                List<string> tags = new List<string>();
                foreach (string tag in temp)
                {
                    if (!String.IsNullOrEmpty(tag))
                    {
                        tags.Add(tag);
                    }
                }
                imageListView2.SuspendLayout();
                imageListView2.Items.Clear();
                if (tags.Count > 1)
                {
                    List<ImageInfo> Result = ErzaDB.GetImagesByTags(new List<string>(tags), true, Form1.Erza);
                    foreach (ImageInfo img in Result)
                    {
                        imageListView2.Items.Add(new ImageInfoAnge(img.ImageID, img.Hash, img.Deleted, img.Favorited, img.FilePath, img.PHash, img.Width, img.Height, img.TagIDs), img.Hash, adaptor);
                    }
                }
                else
                {
                    List<ImageInfo> Result;
                    if (tags.Count == 1)
                    {
                        Result = ErzaDB.GetImagesByTag(tags[0], Form1.Erza);
                    }
                    else
                    {
                        Result = ErzaDB.GetAllImages(false, Form1.Erza);
                    }
                    foreach (ImageInfo img in Result)
                    {
                        imageListView2.Items.Add(new ImageInfoAnge(img.ImageID, img.Hash, img.Deleted, img.Favorited, img.FilePath, img.PHash, img.Width, img.Height, img.TagIDs), img.Hash, adaptor);
                    }
                }
                imageListView2.ResumeLayout();
                imageListView2.EnsureVisible(0);
                this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                return;
            }
            if (SelectIsPartTag())
            {
                imageListView2.SuspendLayout();
                imageListView2.Items.Clear();
                List<ImageInfo> Result = ErzaDB.GetImagesByPartTag(this.tags_textBox.Text, Form1.Erza);
                foreach (ImageInfo img in Result)
                {
                    imageListView2.Items.Add(new ImageInfoAnge(img.ImageID, img.Hash, img.Deleted, img.Favorited, img.FilePath, img.PHash, img.Width, img.Height, img.TagIDs), img.Hash, adaptor);
                }
                imageListView2.ResumeLayout();
                imageListView2.EnsureVisible(0);
                this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                return;
            }
            if (SelectIsMD5())
            {
                ImageInfo temp = ErzaDB.GetImageWithOutTags(this.tags_textBox.Text, Form1.Erza);
                ImageInfoAnge img = new ImageInfoAnge(temp.ImageID, temp.Hash, temp.Deleted, temp.Favorited, temp.FilePath, temp.PHash, temp.Width, temp.Height, temp.TagIDs);
                if (img != null)
                {
                    imageListView2.SuspendLayout();
                    imageListView2.Items.Clear();
                    imageListView2.Items.Add(img, img.Hash, adaptor);
                    imageListView2.ResumeLayout();
                    imageListView2.EnsureVisible(0);
                    this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                }
                else
                {
                    imageListView2.SuspendLayout();
                    imageListView2.Items.Clear();
                    imageListView2.ResumeLayout();
                }
                return;
            }
            if (SelectIsRatioWnH())
            {
                imageListView2.SuspendLayout();
                imageListView2.Items.Clear();
                List<ImageInfoAnge> Result = new List<ImageInfoAnge>();
                string sql = "SELECT image_id, favorited, deleted, width, height, hash, phash, file_path, tags FROM images WHERE deleted = 0 AND file_path IS NOT NULL AND CAST(width AS FLOAT) / CAST(height AS FLOAT) " + this.tags_textBox.Text;
                try
                {
                    using (SQLiteCommand command = new SQLiteCommand(sql, Form1.Erza))
                    {
                        SQLiteDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            long imageID = (long)reader["image_id"];
                            string hash = (string)reader["hash"];
                            bool deleted = Convert.ToBoolean(reader["deleted"]);
                            bool favorited = Convert.ToBoolean(reader["favorited"]);
                            int width = Convert.ToInt32(reader["width"]);
                            int height = Convert.ToInt32(reader["height"]);
                            string file_path = null;
                            byte[] phash = null;
                            List<long> tag_ids = new List<long>();
                            object o = reader["file_path"];
                            if (o != null && o != DBNull.Value)
                            {
                                file_path = (string)o;
                            }
                            o = reader["phash"];
                            if (o != null && o != DBNull.Value)
                            {
                                phash = (byte[])o;
                            }
                            o = reader["tags"];
                            if (o != null && o != DBNull.Value)
                            {
                                tag_ids = ErzaDB.ParseStringOfTagIDs((string)o);
                            }
                            Result.Add(new ImageInfoAnge(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
                        }
                        reader.Close();
                    }
                    foreach (ImageInfoAnge img in Result)
                    {
                        imageListView2.Items.Add(img, img.Hash, adaptor);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                imageListView2.ResumeLayout();
                imageListView2.EnsureVisible(0);

                this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                return;
            }
            if (SelectIsSQL())
            {
                imageListView2.SuspendLayout();
                imageListView2.Items.Clear();
                List<ImageInfoAnge> Result = new List<ImageInfoAnge>();
                string sql = "SELECT image_id, favorited, deleted, width, height, hash, phash, file_path, tags FROM images WHERE deleted = 0 AND file_path IS NOT NULL AND " + this.tags_textBox.Text;
                try
                {
                    using (SQLiteCommand command = new SQLiteCommand(sql, Form1.Erza))
                    {
                        SQLiteDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            long imageID = (long)reader["image_id"];
                            string hash = (string)reader["hash"];
                            bool deleted = Convert.ToBoolean(reader["deleted"]);
                            bool favorited = Convert.ToBoolean(reader["favorited"]);
                            int width = Convert.ToInt32(reader["width"]);
                            int height = Convert.ToInt32(reader["height"]);
                            string file_path = null;
                            byte[] phash = null;
                            List<long> tag_ids = new List<long>();
                            object o = reader["file_path"];
                            if (o != null && o != DBNull.Value)
                            {
                                file_path = (string)o;
                            }
                            o = reader["phash"];
                            if (o != null && o != DBNull.Value)
                            {
                                phash = (byte[])o;
                            }
                            o = reader["tags"];
                            if (o != null && o != DBNull.Value)
                            {
                                tag_ids = ErzaDB.ParseStringOfTagIDs((string)o);
                            }
                            Result.Add(new ImageInfoAnge(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
                        }
                        reader.Close();
                    }
                    foreach (ImageInfoAnge img in Result)
                    {
                        imageListView2.Items.Add(img, img.Hash, adaptor);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                imageListView2.ResumeLayout();
                imageListView2.EnsureVisible(0);

                this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                return;
            }
        }
        private void tags_textBox_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    search_button.PerformClick();
                    break;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1.Erza.Close();
        }

        private void find_similar_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                PHashOptionsForm form = new PHashOptionsForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ImageInfoAnge img = (ImageInfoAnge)imageListView2.SelectedItems[0].VirtualItemKey;
                    List<long> similars = new List<long>();
                    if (img.PHash == null)
                    {
                        MessageBox.Show("Нет Phash");
                        return;
                    }
                    /*using (SQLiteCommand command = new SQLiteCommand("SELECT phash FROM images WHERE image_id = @image_id", Erza))
                    {
                        command.Parameters.AddWithValue("image_id", img.ImageID);
                        object o = command.ExecuteScalar();
                        if (o == null)
                        {
                            MessageBox.Show("Нет Phash");
                            return;
                        }
                        phash = o as byte[];
                    }*/
                    using (SQLiteCommand command = new SQLiteCommand("select image_id, phash from images WHERE phash IS NOT NULL", Erza))
                    {
                        SQLiteDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            long imageid = (long)reader["image_id"];
                            if (imageid == img.ImageID)
                            {
                                similars.Insert(0, imageid);
                            }
                            else
                            {
                                byte[] current_phash = (byte[])reader["phash"];
                                double result = ImagePhash.GetCrossCorrelation(img.PHash, current_phash);
                                if (result >= form.similar)
                                {
                                    similars.Add(imageid);

                                }
                            }
                        }
                        reader.Close();
                    }
                    imageListView2.SuspendLayout();
                    imageListView2.Items.Clear();
                    foreach (long imageid in similars)
                    {
                        ImageInfo temp = ErzaDB.GetImageWithOutTags(imageid, Erza);
                        imageListView2.Items.Add(new ImageInfoAnge(temp.ImageID, temp.Hash, temp.Deleted, temp.Favorited, temp.FilePath, temp.PHash, temp.Width, temp.Height, temp.TagIDs), temp.Hash, adaptor);
                    }
                    imageListView2.ResumeLayout();
                    imageListView2.EnsureVisible(0);
                    this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                }
                form.Dispose();
            }
        }

        private void open_in_explorer_toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                ImageInfoAnge img = (ImageInfoAnge)this.imageListView2.SelectedItems[0].VirtualItemKey;
                Process PrFolder = new Process();
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.CreateNoWindow = true;
                psi.WindowStyle = ProcessWindowStyle.Normal;
                psi.FileName = "explorer";
                psi.Arguments = @"/n, /select, " + img.FilePath;
                PrFolder.StartInfo = psi;
                PrFolder.Start();
            }
        }

        private void add_tag_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                AddTagForm form = new AddTagForm();
                form.Erza = Erza;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (form.NewTags.Length > 0)
                    {
                        SQLiteTransaction transact = Erza.BeginTransaction();
                        foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
                        {
                            ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                            img.AddTags(form.NewTags);
                            //img.AddTags(ErzaDB.GetTagsByImageIDToString(img.ImageID, Erza));
                            ErzaDB.LoadImageToErza(img, img.Tags, Erza);
                            item.Update();
                        }
                        transact.Commit();
                    }
                }
            }
        }

        private void copytagToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                //ImageInfoAnge img = (ImageInfoAnge)this.imageListView2.SelectedItems[0].VirtualItemKey;
                Clipboard.SetText(this.imageListView2.SelectedItems[0].UserComment);
            }
        }

        private void imageListView2_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.Item != null)
            {
                ImageInfoAnge img = (ImageInfoAnge)e.Item.VirtualItemKey;
                //string[] tags = e.Item.UserComment.Split(' ');
                toolTip1.ToolTipTitle = "Тегов " + img.Tags.Count.ToString();
                StringBuilder tt = new StringBuilder();
                //tt.Append("Тегов " + tags.Length.ToString() + "\n");
                StringBuilder str = new StringBuilder();
                foreach (string tag in img.Tags)
                {
                    str.Append(tag);
                    if (str.Length > 75)
                    {
                        tt.Append(str);
                        tt.AppendLine();
                        str.Clear();
                    }
                }
                //toolTip1.SetToolTip(imageListView2, e.Item.UserComment.Replace(' ', '\n'));
                //toolTip1.SetToolTip(imageListView2, tt.ToString());
                //toolTip1.Show(tt.ToString(), imageListView2);
                toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
                toolStripStatusLabel2.Text = "Тегов: " + img.Tags.Count.ToString();
                //toolStripStatusLabel2.ToolTipText = tt.ToString();
                toolTip1.SetToolTip(statusStrip1, tt.ToString());
            }
        }

        private void no_tags_toolStripMenuItem_Click(object sender, EventArgs e)
        {
            tags_textBox.Text = String.Empty;
            imageListView2.SuspendLayout();
            imageListView2.Items.Clear();
            List<ImageInfoAnge> Result = new List<ImageInfoAnge>();
            using (SQLiteCommand command = new SQLiteCommand())
            {
                command.CommandText = "SELECT image_id, hash, deleted, file_path, width, height, favorited, phash, tags FROM images WHERE deleted = 0 AND tags IS NULL;";
                command.Connection = Form1.Erza;
                SQLiteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    long imageID = (long)reader["image_id"];
                    string hash = (string)reader["hash"];
                    bool deleted = Convert.ToBoolean(reader["deleted"]);
                    bool favorited = Convert.ToBoolean(reader["favorited"]);
                    int width = Convert.ToInt32(reader["width"]);
                    int height = Convert.ToInt32(reader["height"]);
                    string file_path = null;
                    byte[] phash = null;
                    List<long> tag_ids = new List<long>();
                    object o = reader["file_path"];
                    if (o != null && o != DBNull.Value)
                    {
                        file_path = (string)o;
                    }
                    o = reader["phash"];
                    if (o != null && o != DBNull.Value)
                    {
                        phash = (byte[])o;
                    }
                    o = reader["tags"];
                    if (o != null && o != DBNull.Value)
                    {
                        tag_ids = ErzaDB.ParseStringOfTagIDs((string)o);
                    }
                    Result.Add(new ImageInfoAnge(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
                }
                reader.Close();
            }
            foreach (ImageInfoAnge img in Result)
            {
                imageListView2.Items.Add(img, img.Hash, adaptor);
            }
            imageListView2.ResumeLayout();
            imageListView2.EnsureVisible(0);
            this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
        }

        private void add_to_favorited_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
                {
                    ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                    ErzaDB.SetImageFavorit(img.ImageID, true, Erza);
                }
            }
        }

        private void remove_from_favorited_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.imageListView2.SelectedItems.Count > 0)
            {
                foreach (ImageListViewItem item in this.imageListView2.SelectedItems)
                {
                    ImageInfoAnge img = (ImageInfoAnge)item.VirtualItemKey;
                    ErzaDB.SetImageFavorit(img.ImageID, false, Erza);
                }
            }
        }

        private void view_favorited_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tags_textBox.Text = String.Empty;
            imageListView2.SuspendLayout();
            imageListView2.Items.Clear();
            List<ImageInfoAnge> Result = new List<ImageInfoAnge>();
            using (SQLiteCommand command = new SQLiteCommand())
            {
                command.CommandText = "SELECT image_id, hash, deleted, file_path, width, height, favorited, phash, tags FROM images WHERE deleted = 0 AND favorited = 1";
                command.Connection = Form1.Erza;
                SQLiteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    long imageID = (long)reader["image_id"];
                    string hash = (string)reader["hash"];
                    bool deleted = Convert.ToBoolean(reader["deleted"]);
                    bool favorited = Convert.ToBoolean(reader["favorited"]);
                    int width = Convert.ToInt32(reader["width"]);
                    int height = Convert.ToInt32(reader["height"]);
                    string file_path = null;
                    byte[] phash = null;
                    List<long> tag_ids = new List<long>();
                    object o = reader["file_path"];
                    if (o != null && o != DBNull.Value)
                    {
                        file_path = (string)o;
                    }
                    o = reader["phash"];
                    if (o != null && o != DBNull.Value)
                    {
                        phash = (byte[])o;
                    }
                    o = reader["tags"];
                    if (o != null && o != DBNull.Value)
                    {
                        tag_ids = ErzaDB.ParseStringOfTagIDs((string)o);
                    }
                    Result.Add(new ImageInfoAnge(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
                }
                reader.Close();
            }
            foreach (ImageInfoAnge img in Result)
            {
                imageListView2.Items.Add(img, img.Hash, adaptor);
            }
            imageListView2.ResumeLayout();
            imageListView2.EnsureVisible(0);
            this.toolStripStatusLabel1.Text = "Изображений найдено: " + imageListView2.Items.Count.ToString();
        }

        private void imageListView2_SelectionChanged(object sender, EventArgs e)
        {
            if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift) 
            {
                //MessageBox.Show(imageListView2.SelectedItems[0].Index.ToString() + "|" + imageListView2.SelectedItems[imageListView2.SelectedItems.Count - 1].Index.ToString());
                if (this.imageListView2.SelectedItems.Count > 1)
                {
                    int start = imageListView2.SelectedItems[0].Index;
                    int end = imageListView2.SelectedItems[imageListView2.SelectedItems.Count - 1].Index;
                    for (int i = start; i <= end; i++)
                    {
                        imageListView2.Items[i].Selected = true;
                    }
                }
            }
        }
    }
}
