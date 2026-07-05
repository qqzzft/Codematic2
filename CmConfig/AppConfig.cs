using System;
using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace Maticsoft.CmConfig
{
    public class AppSettings
    {
        private string _appstart;
        private string _startuppage;
        private string _homepage;
        private string _templatefolder = "Template";
        private bool _setup = false;
        private string _language = "zh-cn";

        [XmlElement]
        public string AppStart
        {
            set { _appstart = value; }
            get { return _appstart; }
        }

        [XmlElement]
        public string StartUpPage
        {
            set { _startuppage = value; }
            get { return _startuppage; }
        }

        [XmlElement]
        public string HomePage
        {
            set { _homepage = value; }
            get { return _homepage; }
        }

        [XmlElement]
        public string TemplateFolder
        {
            set { _templatefolder = value; }
            get { return _templatefolder; }
        }

        [XmlElement]
        public bool Setup
        {
            set { _setup = value; }
            get { return _setup; }
        }

        [XmlElement]
        public string Language
        {
            set { _language = value; }
            get { return _language; }
        }
    }

    public class AppConfig
    {
        private static AppSettings _cachedSettings;
        private static readonly object _lockObj = new object();

        public static AppSettings GetSettings()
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

                AppSettings data = null;
                XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                try
                {
                    string fileName = Path.Combine(Application.StartupPath, "appconfig.config");
                    using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        data = (AppSettings)serializer.Deserialize(fs);
                    }
                }
                catch
                {
                    data = new AppSettings();
                }

                _cachedSettings = data;
                return data;
            }
        }

        public static void SaveSettings(AppSettings data)
        {
            if (data == null)
            {
                return;
            }

            lock (_lockObj)
            {
                try
                {
                    string fileName = Path.Combine(Application.StartupPath, "appconfig.config");
                    XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));

                    using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        serializer.Serialize(fs, data);
                    }

                    _cachedSettings = data;
                }
                catch
                {
                }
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
