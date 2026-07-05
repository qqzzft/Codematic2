using System;
using System.IO;
using System.Xml.Serialization;

namespace Maticsoft.CmConfig
{
    public class ProSettings
    {
        private string _mode = "";
        private string _fileext = "";
        private string _fileextdel = "";
        private string _sourceDirectory;
        private string _targetDirectory;

        [XmlElement]
        public string Mode
        {
            set { _mode = value; }
            get { return _mode; }
        }

        [XmlElement]
        public string FileExt
        {
            set { _fileext = value; }
            get { return _fileext; }
        }

        [XmlElement]
        public string FileExtDel
        {
            set { _fileextdel = value; }
            get { return _fileextdel; }
        }

        [XmlElement]
        public string SourceDirectory
        {
            set { _sourceDirectory = value; }
            get { return _sourceDirectory; }
        }

        [XmlElement]
        public string TargetDirectory
        {
            set { _targetDirectory = value; }
            get { return _targetDirectory; }
        }
    }

    public class ProConfig
    {
        private static ProSettings _cachedSettings;
        private static readonly object _lockObj = new object();
        private const string ConfigFileName = "ProConfig.config";

        public static ProSettings GetSettings()
        {
            if (_cachedSettings != null)
            {
                return _cachedSettings;
            }

            lock (_lockObj)
            {
                if (_cachedSettings != null)
                {
                    return _cachedSettings;
                }

                ProSettings data = null;
                XmlSerializer serializer = new XmlSerializer(typeof(ProSettings));
                try
                {
                    using (FileStream fs = new FileStream(ConfigFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        data = (ProSettings)serializer.Deserialize(fs);
                    }
                }
                catch
                {
                    data = new ProSettings();
                }

                _cachedSettings = data;
                return data;
            }
        }

        public static void SaveSettings(ProSettings data)
        {
            if (data == null)
            {
                return;
            }

            lock (_lockObj)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProSettings));

                using (FileStream fs = new FileStream(ConfigFileName, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    serializer.Serialize(fs, data);
                }

                _cachedSettings = data;
            }
        }

        public static void RefreshCache()
        {
            lock (_lockObj)
            {
                _cachedSettings = null;
            }
        }
    }
}
