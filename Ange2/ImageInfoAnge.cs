using System;
using System.Collections.Generic;
using System.Text;

namespace Ange
{
    public class ImageInfoAnge : ErzaLib2.ImageInfo
    {
        public List<string> Tags;
        public ImageInfoAnge(long imageID, string hash, bool deleted, bool favorited, string filePath, byte[] pHash, int width, int height, List<long> tagIDs): base(imageID, hash, deleted, favorited, filePath, pHash, width, height, tagIDs)
        {
            Tags = new List<string>();
        }
        public ImageInfoAnge(long imageID, string hash, bool deleted, bool favorited) : this(imageID, hash, deleted, favorited, null, null, 0, 0, new List<long>()) { }

        public ImageInfoAnge(long imageID, string hash) : this(imageID, hash, false, false) { }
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
        public void AddStringOfTags(string tagsString)
        {
            if (string.IsNullOrWhiteSpace(tagsString)) return;

            string[] tagsArray = tagsString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            AddTags(tagsArray);
        }
    }
}
