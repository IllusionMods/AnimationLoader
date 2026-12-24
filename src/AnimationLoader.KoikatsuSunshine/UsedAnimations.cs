//
// Save key of used animations
//
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

using BepInEx.Logging;


namespace AnimationLoader
{
    [XmlRoot("Animations")]
    [Serializable]
    public class UsedAnimations
    {
        [XmlElement]
        public HashSet<string> Keys = [];

        private static readonly string _path = Path.Combine(UserData.Path, "save");
        private static readonly string _fileName = $"{_path}/animations.xml";
        private static readonly XmlSerializer _xmlSerializer = new(typeof(UsedAnimations));
        private static readonly FileInfo _fileInfo = new(_fileName);

        public override string ToString()
        {
            var sb = new StringBuilder();
            var total = Keys.Count;
            var count = 0;

            foreach (var animation in Keys.OrderBy(x => x))
            {
                count++;
                if (count == total)
                {
                    sb.Append(animation);
                }
                else
                {
                    sb.Append($"{animation}, ");
                }
            }
            return "{ " + sb.ToString() + " }";
        }

        public void Save()
        {
            _fileInfo.Directory.Create();
            StreamWriter writer = new(_fileName);
            _xmlSerializer.Serialize(writer.BaseStream, this);
            writer.Close();
        }

        public void Read()
        {
            if (!_fileInfo.Exists)
            {
                return;
            }

            try
            {
                using StreamReader reader = new(_fileName);
                var tmp = (UsedAnimations)_xmlSerializer.Deserialize(reader.BaseStream);
                // This can be removed later for some reason was using a List instead of
                // a HashSet Removing duplicates.
                foreach (var e in tmp.Keys)
                {
                    Keys.Add(e);
                }
            }
            catch (Exception ex)
            {
                // Not worth stopping the plugin for, only the "New" labels are lost
                Log.Level(LogLevel.Warning, $"0034: Could not read used animations from " +
                    $"[{_fileName}], they will all show as new - {ex.Message}");
            }
        }
    }
}
