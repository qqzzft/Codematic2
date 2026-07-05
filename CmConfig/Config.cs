using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using System.Windows.Forms;

namespace Maticsoft.CmConfig
{
    public class ModuleSettings
    {
        private string _procprefix = "UP_";
        private string _projectname = "demo";
        private string _namespace = "Maticsoft";
        private string _folder = "Folder";
        private string _appframe = "f3";
        private string _daltype = "";
        private string _blltype = "";
        private string _webtype = "";
        private string _editfont = "新宋体";
        private float _editfontsize = 9;
        private string _dbHelperName = "DbHelperSQL";
        private string _modelPrefix = "";
        private string _modelSuffix = "";
        private string _bllPrefix = "";
        private string _bllSuffix = "";
        private string _dalPrefix = "";
        private string _dalSuffix = "";
        private string _tabnameRule = "same";
        private string _webTemplatepath = "";

        [XmlElement]
        public string ProcPrefix
        {
            set { _procprefix = value; }
            get { return _procprefix; }
        }

        [XmlElement]
        public string ProjectName
        {
            set { _projectname = value; }
            get { return _projectname; }
        }

        [XmlElement]
        public string Namepace
        {
            set { _namespace = value; }
            get { return _namespace; }
        }

        [XmlIgnore]
        public string Namespace
        {
            set { _namespace = value; }
            get { return _namespace; }
        }

        [XmlElement]
        public string Folder
        {
            set { _folder = value; }
            get { return _folder; }
        }

        [XmlElement]
        public string AppFrame
        {
            set { _appframe = value; }
            get { return _appframe; }
        }

        [XmlElement]
        public string DALType
        {
            set { _daltype = value; }
            get { return _daltype; }
        }

        [XmlElement]
        public string BLLType
        {
            set { _blltype = value; }
            get { return _blltype; }
        }

        [XmlElement]
        public string WebType
        {
            set { _webtype = value; }
            get { return _webtype; }
        }

        [XmlElement]
        public string EditFont
        {
            set { _editfont = value; }
            get { return _editfont; }
        }

        [XmlElement]
        public float EditFontSize
        {
            set { _editfontsize = value; }
            get { return _editfontsize; }
        }

        [XmlElement]
        public string DbHelperName
        {
            set { _dbHelperName = value; }
            get { return _dbHelperName; }
        }

        [XmlElement]
        public string ModelPrefix
        {
            set { _modelPrefix = value; }
            get { return _modelPrefix; }
        }

        [XmlElement]
        public string ModelSuffix
        {
            set { _modelSuffix = value; }
            get { return _modelSuffix; }
        }

        [XmlElement]
        public string BLLPrefix
        {
            set { _bllPrefix = value; }
            get { return _bllPrefix; }
        }

        [XmlElement]
        public string BLLSuffix
        {
            set { _bllSuffix = value; }
            get { return _bllSuffix; }
        }

        [XmlElement]
        public string DALPrefix
        {
            set { _dalPrefix = value; }
            get { return _dalPrefix; }
        }

        [XmlElement]
        public string DALSuffix
        {
            set { _dalSuffix = value; }
            get { return _dalSuffix; }
        }

        [XmlElement]
        public string TabNameRule
        {
            set { _tabnameRule = value; }
            get { return _tabnameRule; }
        }

        [XmlElement]
        public string WebTemplatePath
        {
            set { _webTemplatepath = value; }
            get { return _webTemplatepath; }
        }
    }

    public class ModuleConfig
    {
        private static ModuleSettings _cachedSettings;
        private static readonly object _lockObj = new object();

        public static ModuleSettings GetSettings()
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

                ModuleSettings data = null;
                XmlSerializer serializer = new XmlSerializer(typeof(ModuleSettings));
                try
                {
                    string fileName = Path.Combine(Application.StartupPath, "config.xml");
                    using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        data = (ModuleSettings)serializer.Deserialize(fs);
                    }
                }
                catch (Exception)
                {
                    data = new ModuleSettings();
                }

                _cachedSettings = data;
                return data;
            }
        }

        public static void SaveSettings(ModuleSettings data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            lock (_lockObj)
            {
                string fileName = Path.Combine(Application.StartupPath, "config.xml");
                XmlSerializer serializer = new XmlSerializer(typeof(ModuleSettings));

                using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None))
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
