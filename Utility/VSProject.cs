using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Maticsoft.Utility
{
    public class VSProject
    {
        #region 修改项目文件

        public void AddClass(string filename, string classname)
        {
            if (string.IsNullOrEmpty(filename) || !File.Exists(filename))
            {
                return;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(filename);
            string name = doc.DocumentElement.FirstChild.Name;
            switch (name)
            {
                case "CSHARP":
                    AddClass2003(filename, classname);
                    break;
                case "PropertyGroup":
                    AddClass2005(filename, classname);
                    break;
            }
        }

        public void AddClass2003(string filename, string classname)
        {
            if (string.IsNullOrEmpty(filename) || !File.Exists(filename))
            {
                return;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(filename);
            foreach (XmlElement xmlFirstElement in doc.DocumentElement.ChildNodes)
            {
                foreach (XmlElement xmlSecondElement in xmlFirstElement)
                {
                    if (xmlSecondElement.Name == "Files")
                    {
                        foreach (XmlElement xmlThreeElement in xmlSecondElement)
                        {
                            if (xmlThreeElement.Name == "Include")
                            {
                                XmlElement elem = doc.CreateElement("File", doc.DocumentElement.NamespaceURI);
                                elem.SetAttribute("RelPath", classname);
                                elem.SetAttribute("SubType", "Code");
                                elem.SetAttribute("BuildAction", "Compile");
                                xmlThreeElement.AppendChild(elem);
                                break;
                            }
                        }
                    }
                }
            }
            doc.Save(filename);
        }

        public void AddClass2005(string filename, string classname)
        {
            AddCompileItem(filename, classname);
        }

        public void AddClass2008(string filename, string classname)
        {
            AddCompileItem(filename, classname);
        }

        public void AddClass2005Aspx(string filename, string aspxname)
        {
            AddCompileItem(filename, aspxname);
        }

        private static void AddCompileItem(string filename, string itemName)
        {
            if (string.IsNullOrEmpty(filename) || !File.Exists(filename))
            {
                return;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(filename);
            foreach (XmlElement xmlFirstElement in doc.DocumentElement.ChildNodes)
            {
                if (xmlFirstElement.Name == "ItemGroup" && xmlFirstElement.ChildNodes.Count > 0)
                {
                    string type = xmlFirstElement.ChildNodes[0].Name;
                    if (type == "Compile")
                    {
                        XmlElement elem = doc.CreateElement("Compile", doc.DocumentElement.NamespaceURI);
                        elem.SetAttribute("Include", itemName);
                        xmlFirstElement.AppendChild(elem);
                        break;
                    }
                }
            }
            doc.Save(filename);
        }

        #endregion

        #region 向类文件增加方法

        public void AddMethodToClass(string classFile, string strContent)
        {
            if (string.IsNullOrEmpty(classFile) || !File.Exists(classFile))
            {
                return;
            }

            string content = File.ReadAllText(classFile, Encoding.Default);
            if (content.IndexOf(" class ", StringComparison.Ordinal) <= 0)
            {
                return;
            }

            int n1 = content.LastIndexOf("}", StringComparison.Ordinal);
            if (n1 <= 0)
            {
                return;
            }

            string temp = content.Substring(0, n1 - 1);
            int n2 = temp.LastIndexOf("}", StringComparison.Ordinal);
            if (n2 <= 0)
            {
                return;
            }

            string beforeClass = content.Substring(0, n2 - 1);
            string lastStr = beforeClass + "\r\n" + strContent + "\r\n}\r\n}";

            File.WriteAllText(classFile, lastStr, Encoding.Default);
        }

        #endregion
    }
}
