using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ErzaLib2;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Shipwreck.Phash;

namespace Risa;

public partial class MainViewModel : ObservableObject
{
    public readonly List<ImageItem> _allImages = new();
    public int CountImages { get { return _allImages.Count; } }

    // Опорный элемент для выделения диапазона через Shift
    private ImageItem? _anchorItem;

    public ObservableCollection<List<ImageItem>> ImageRows { get; } = new();

    [ObservableProperty]
    private int _selectedCount = 0;

    [ObservableProperty]
    private int _columnsCount = 4;

    public MainViewModel()
    {
        /*string folder = @"D:\previews";

        if (Directory.Exists(folder))
        {
            var files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase));

            foreach (var file in files)
            {
                _allImages.Add(new ImageItem(file, Path.GetFileName(file)));
            }
        }*/
        //LoadAllImages();
    }
    public void LoadAllImages()
    {
        List<ImageInfo> Result = ErzaDB.GetAllImages(false, MainWindow.Erza);
        _allImages.Clear();
        foreach (ImageInfo img in Result)
        {
            //imageListView2.Items.Add(img, img.Hash, adaptor);
            _allImages.Add(new ImageItem(img));
        }
        //this.ResultText.Text = "Изображений найдено: " + Result.Count.ToString();
        RebuildRows();
    }
    public void LoadImagesByTags(List<string> Tags)
    {
        _allImages.Clear();
        if (Tags.Count > 1)
        {
            List<ImageInfo> Result = ErzaDB.GetImagesByTags(Tags, false, MainWindow.Erza);
            foreach (ImageInfo img in Result)
            {
                _allImages.Add(new ImageItem(img));
            }
        }
        else
        {
            List<ImageInfo> Result;
            if (Tags.Count == 1)
            {
                Result = ErzaDB.GetImagesByTag(Tags[0], MainWindow.Erza);
            }
            else
            {
                Result = ErzaDB.GetAllImages(false, MainWindow.Erza);
            }
            foreach (ImageInfo img in Result)
            {
                _allImages.Add(new ImageItem(img));
            }
        }
        RebuildRows();
    }
    public void LoadImagesByTagsOr(List<string> Tags)
    {
        if (Tags.Count > 1)
        {
            List<ImageInfo> Result = ErzaDB.GetImagesByTags(Tags, true, MainWindow.Erza);
            _allImages.Clear();
            foreach (ImageInfo img in Result)
            {
                _allImages.Add(new ImageItem(img));
            }
        }
        else
        {
            List<ImageInfo> Result;
            if (Tags.Count == 1)
            {
                Result = ErzaDB.GetImagesByTag(Tags[0], MainWindow.Erza);
            }
            else
            {
                Result = ErzaDB.GetAllImages(false, MainWindow.Erza);
            }
            _allImages.Clear();
            foreach (ImageInfo img in Result)
            {
                _allImages.Add(new ImageItem(img));
            }
        }
        RebuildRows();
    }
    public void LoadImagesByPartTag(string PartTag)
    {
        List<ImageInfo> Result = ErzaDB.GetImagesByPartTag(PartTag, MainWindow.Erza);
        _allImages.Clear();
        foreach (ImageInfo img in Result)
        {
            _allImages.Add(new ImageItem(img));
        }
        RebuildRows();
    }
    public void LoadImagesByMD5(string MD5)
    {
        _allImages.Clear();
        ImageInfo img = ErzaDB.GetImageWithOutTags(MD5, MainWindow.Erza);
        if (img != null)
        {
            _allImages.Add(new ImageItem(img));
        }
        RebuildRows();
    }
    public void LoadImagesByRatioWnH(string Ratio)
    {
        _allImages.Clear();
        List<ImageInfo> Result = new List<ImageInfo>();
        string sql = "SELECT image_id, favorited, deleted, width, height, hash, phash, file_path, tags FROM images WHERE deleted = 0 AND file_path IS NOT NULL AND CAST(width AS FLOAT) / CAST(height AS FLOAT) " + Ratio;
        try
        {
            using (SQLiteCommand command = new SQLiteCommand(sql, MainWindow.Erza))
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
                    string? file_path = null;
                    byte[]? phash = null;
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
                    Result.Add(new ImageInfo(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
                }
                reader.Close();
            }
            foreach (ImageInfo img in Result)
            {
                _allImages.Add(new ImageItem(img));
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show(ex.Message);
        }
        RebuildRows();
    }
    public void LoadImagesBySQL(string SQL)
    {
        _allImages.Clear();
        List<ImageInfo> Result = new List<ImageInfo>();
        string sql = "SELECT image_id, favorited, deleted, width, height, hash, phash, file_path, tags FROM images WHERE deleted = 0 AND file_path IS NOT NULL AND " + SQL;
        try
        {
            using (SQLiteCommand command = new SQLiteCommand(sql, MainWindow.Erza))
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
                    string? file_path = null;
                    byte[]? phash = null;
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
                    Result.Add(new ImageInfo(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
                }
                reader.Close();
            }
            foreach (ImageInfo img in Result)
            {
                _allImages.Add(new ImageItem(img));
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show(ex.Message);
        }
        RebuildRows();
    }
    public void LoadImagesByNoTags()
    {
        _allImages.Clear();
        List<ImageInfo> Result = new List<ImageInfo>();
        using (SQLiteCommand command = new SQLiteCommand())
        {
            command.CommandText = "SELECT image_id, hash, deleted, file_path, width, height, favorited, phash, tags FROM images WHERE deleted = 0 AND tags IS NULL;";
            command.Connection = MainWindow.Erza;
            SQLiteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long imageID = (long)reader["image_id"];
                string hash = (string)reader["hash"];
                bool deleted = Convert.ToBoolean(reader["deleted"]);
                bool favorited = Convert.ToBoolean(reader["favorited"]);
                int width = Convert.ToInt32(reader["width"]);
                int height = Convert.ToInt32(reader["height"]);
                string? file_path = null;
                byte[]? phash = null;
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
                Result.Add(new ImageInfo(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
            }
            reader.Close();
        }
        foreach (ImageInfo img in Result)
        {
            _allImages.Add(new ImageItem(img));
        }
        RebuildRows();
    }
    public void LoadImagesByFavorited()
    {
        _allImages.Clear();
        List<ImageInfo> Result = new List<ImageInfo>();
        using (SQLiteCommand command = new SQLiteCommand())
        {
            command.CommandText = "SELECT image_id, hash, deleted, file_path, width, height, favorited, phash, tags FROM images WHERE deleted = 0 AND favorited = 1";
            command.Connection = MainWindow.Erza;
            SQLiteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long imageID = (long)reader["image_id"];
                string hash = (string)reader["hash"];
                bool deleted = Convert.ToBoolean(reader["deleted"]);
                bool favorited = Convert.ToBoolean(reader["favorited"]);
                int width = Convert.ToInt32(reader["width"]);
                int height = Convert.ToInt32(reader["height"]);
                string? file_path = null;
                byte[]? phash = null;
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
                Result.Add(new ImageInfo(imageID, hash, deleted, favorited, file_path, phash, width, height, tag_ids));
            }
            reader.Close();
        }
        foreach (ImageInfo img in Result)
        {
            _allImages.Add(new ImageItem(img));
        }
        RebuildRows();
    }
    public void LoadImagesBySimillar(ImageItem Item, double Simillar)
    {
        _allImages.Clear();
        List<ImageInfo> Result = new List<ImageInfo>();
        List<long> similars = new List<long>();
        using (SQLiteCommand command = new SQLiteCommand("select image_id, phash from images WHERE phash IS NOT NULL", MainWindow.Erza))
        {
            SQLiteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long imageid = (long)reader["image_id"];
                if (imageid == Item.ImageInfo.ImageID)
                {
                    similars.Insert(0, imageid);
                }
                else
                {
                    byte[] current_phash = (byte[])reader["phash"];
                    double result = ImagePhash.GetCrossCorrelation(Item.ImageInfo.PHash, current_phash);
                    if (result >= Simillar)
                    {
                        similars.Add(imageid);
                    }
                }
            }
            reader.Close();
        }
        foreach (long img_id in similars)
        {
            ImageInfo? temp = ErzaDB.GetImageWithOutTags(img_id, MainWindow.Erza);
            if (temp != null)
            {
                _allImages.Add(new ImageItem(temp));
            }
        }
        RebuildRows();
    }
    public void UpdateColumns(int newColumns)
    {
        if (newColumns < 1) newColumns = 1;
        if (ColumnsCount == newColumns && ImageRows.Count > 0) return;

        ColumnsCount = newColumns;
        RebuildRows();
    }

    private void RebuildRows()
    {
        ImageRows.Clear();
        foreach (var chunk in _allImages.Chunk(ColumnsCount))
        {
            ImageRows.Add(chunk.ToList());
        }
    }

    // Логика выделения: обычный клик, Ctrl+клик, Shift+клик, Ctrl+Shift+клик
    public void HandleSelection(ImageItem clickedItem, bool isCtrlPressed, bool isShiftPressed)
    {
        if (isShiftPressed && _anchorItem != null)
        {
            int anchorIndex = _allImages.IndexOf(_anchorItem);
            int currentIndex = _allImages.IndexOf(clickedItem);

            if (anchorIndex != -1 && currentIndex != -1)
            {
                int start = Math.Min(anchorIndex, currentIndex);
                int end = Math.Max(anchorIndex, currentIndex);

                // Если Ctrl НЕ зажат, сбрасываем выделение вне нового диапазона
                if (!isCtrlPressed)
                {
                    for (int i = 0; i < _allImages.Count; i++)
                    {
                        _allImages[i].IsSelected = (i >= start && i <= end);
                    }
                }
                else
                {
                    // Если зажат Ctrl + Shift, добавляем диапазон к уже выделенным
                    for (int i = start; i <= end; i++)
                    {
                        _allImages[i].IsSelected = true;
                    }
                }
            }
        }
        else if (isCtrlPressed)
        {
            // Инвертируем состояние конкретного элемента и обновляем якорь
            clickedItem.IsSelected = !clickedItem.IsSelected;
            _anchorItem = clickedItem;
        }
        else
        {
            // Одиночный клик: снимаем выделение со всех и выделяем текущий
            foreach (var item in _allImages)
            {
                item.IsSelected = (item == clickedItem);
            }
            _anchorItem = clickedItem;
        }

        SelectedCount = _allImages.Count(x => x.IsSelected);
    }
    // Правый клик: если плитка еще не выделена, выделяем только её
    public void SelectOnRightClick(ImageItem clickedItem)
    {
        if (!clickedItem.IsSelected)
        {
            HandleSelection(clickedItem, isCtrlPressed: false, isShiftPressed: false);
        }
    }

    public void RemoveSelected(List<ImageItem> items)
    {
        foreach (var item in items)
        {
            item.Thumbnail?.Dispose(); // Освобождаем память
            _allImages.Remove(item);
            ErzaDB.DeleteImage(item.ImageInfo.ImageID, MainWindow.Erza);
            RecycleBinService.MoveToRecycleBin(item.ImageInfo.FilePath);
        }

        SelectedCount = 0;
        RebuildRows(); // Перестраиваем сетку без удаленных элементов
    }
}