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
        public bool Deleted = false;
        public bool Favorited = false;
        public long ImageID = -1;
        public string? Hash = null;
        public string? FilePath = null;
        public int Width = 0;
        public int Height = 0;
        public byte[]? PHash;
        public List<string> Tags = new List<string>();
        public List<long> TagIDs = new List<long>();
        public string GetStringOfTags()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < this.Tags.Count; i++)
            {
                if (i == 0)
                {
                    sb.Append(this.Tags[i]);
                }
                else
                {
                    sb.Append(' ');
                    sb.Append(this.Tags[i]);
                }
            }
            return sb.ToString();
        }
        public void AddTag(string tag)
        {
            if (!string.IsNullOrEmpty(tag) && !this.Tags.Contains(tag))
            {
                this.Tags.Add(tag);
            }
        }
        public void AddTag(long tag_id)
        {
            if (! !this.TagIDs.Contains(tag_id))
            {
                this.TagIDs.Add(tag_id);
            }
        }
        public void AddTags(IEnumerable<string> tags)
        {
            if (tags == null) return;
            foreach (string tag in tags)
            {
                if (!string.IsNullOrEmpty(tag) && !this.Tags.Contains(tag))
                {
                    this.Tags.Add(tag);
                }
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


        public void AddStringOfTags(string tagsString)
        {
            if (string.IsNullOrWhiteSpace(tagsString)) return;

            string[] tagsArray = tagsString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            AddTags(tagsArray);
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
