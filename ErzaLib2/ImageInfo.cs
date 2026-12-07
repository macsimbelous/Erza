/* Copyright © Macsim Belous 2013 */
/* This file is part of ErzaLib.

    Foobar is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    Foobar is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with Foobar.  If not, see <http://www.gnu.org/licenses/>.*/
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace ErzaLib2
{
    public class ImageInfo
    {
        public bool Deleted;
        public bool Favorited;
        public long ImageID;
        public string Hash;
        public string? FilePath;
        public byte[]? PHash;
        public int Width;
        public int Height;
        public List<long> TagIDs;
        public ImageInfo(long imageID, string hash, bool deleted, bool favorited, string? filePath, byte[]? pHash, int width, int height, List<long> tagIDs)
        {
            Deleted = deleted;
            Favorited = favorited;
            ImageID = imageID;
            Hash = hash;
            FilePath = filePath;
            PHash = pHash;
            Width = width;
            Height = height;
            TagIDs = tagIDs;
        }
        public ImageInfo(long  imageID, string hash, bool deleted, bool favorited): this(imageID, hash, deleted, favorited, null, null, 0, 0, new List<long>()) { }
        public ImageInfo(long imageID, string hash) : this(imageID, hash, false, false) { }
        public void AddTag(long tag_id)
        {
            if (! !this.TagIDs.Contains(tag_id))
            {
                this.TagIDs.Add(tag_id);
            }
        }
        public void AddTagIDs(IEnumerable<long> tagIds)
        {
            if (tagIds == null) return;

            foreach (long id in tagIds)
            {
                if (id > 0 && !TagIDs.Contains(id))
                {
                    TagIDs.Add(id);
                }
            }
        }
        public void AddStringOfTagIDs(string tagIDsString)
        {
            if (string.IsNullOrWhiteSpace(tagIDsString)) return;

            var parsedIds = tagIDsString
                .Split('#', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => long.TryParse(s, out long id) ? id : 0); // Невалидные строки станут нулями и отсеются в AddTagIDs

            AddTagIDs(parsedIds);
        }
        public string GetStringOfTagIDs()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("#");
            foreach (long tag_id in TagIDs)
            {
                sb.Append(tag_id.ToString());
                sb.Append("#");
            }
            return sb.ToString();
        }
        public override string ToString()
        {
            return Hash;
        }
        public static bool IsImageFile(string FilePath)
        {
            string ext = Path.GetExtension(FilePath);
            switch (ext.ToLower())
            {
                case ".jpg":
                    return true;
                case ".jpeg":
                    return true;
                case ".jpe":
                    return true;
                case ".png":
                    return true;
                case ".bmp":
                    return true;
                case ".gif":
                    return true;
                case ".tif":
                    return true;
                case ".tiff":
                    return true;
                case ".webp":
                    return true;
                case ".avif":
                    return true;
            }
            return false;
        }
    }
}
