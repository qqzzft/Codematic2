using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Maticsoft.Utility
{
    public class INIFile
    {
        private const int DefaultBufferSize = 255;
        public string path;

        public INIFile(string iniPath)
        {
            path = iniPath;
        }

        #region P/Invoke 声明

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern int GetPrivateProfileString(string section, string key, string defVal, byte[] retVal, int size, string filePath);

        #endregion

        #region 写INI

        public void IniWriteValue(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, path);
        }

        #endregion

        #region 删除ini配置

        public void ClearAllSection()
        {
            IniWriteValue(null, null, null);
        }

        public void ClearSection(string section)
        {
            IniWriteValue(section, null, null);
        }

        #endregion

        #region 读取INI

        public string IniReadValue(string section, string key)
        {
            StringBuilder temp = new StringBuilder(DefaultBufferSize);
            GetPrivateProfileString(section, key, string.Empty, temp, DefaultBufferSize, path);
            return temp.ToString();
        }

        public byte[] IniReadValues(string section, string key)
        {
            byte[] temp = new byte[DefaultBufferSize];
            GetPrivateProfileString(section, key, string.Empty, temp, DefaultBufferSize, path);
            return temp;
        }

        public string[] IniReadValues()
        {
            byte[] allSection = IniReadValues(null, null);
            return ByteToString(allSection);
        }

        private string[] ByteToString(byte[] sectionByte)
        {
            if (sectionByte == null || sectionByte.Length == 0)
            {
                return new string[0];
            }

            string sections = Encoding.ASCII.GetString(sectionByte);
            string[] sectionList = sections.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            return sectionList;
        }

        public string[] IniReadValues(string section)
        {
            byte[] sectionByte = IniReadValues(section, null);
            return ByteToString(sectionByte);
        }

        #endregion
    }
}
