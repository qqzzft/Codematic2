using System;
using System.Text;

namespace Maticsoft.Utility
{
    public class StringPlus
    {
        private readonly StringBuilder _str;

        public string Value
        {
            get { return _str.ToString(); }
        }

        public int Length
        {
            get { return _str.Length; }
        }

        public StringPlus()
        {
            _str = new StringBuilder();
        }

        public StringPlus(int capacity)
        {
            _str = new StringBuilder(capacity);
        }

        #region 增加Tab空格缩进或间隔

        public string Space(int spaceNum)
        {
            if (spaceNum <= 0)
            {
                return string.Empty;
            }
            return new string('\t', spaceNum);
        }

        #endregion

        #region 增加文本

        public StringPlus Append(string text)
        {
            _str.Append(text);
            return this;
        }

        public StringPlus Append(char c, int count)
        {
            _str.Append(c, count);
            return this;
        }

        #endregion

        #region 追加一行文本，带回车换行。

        public StringPlus AppendLine()
        {
            _str.Append("\r\n");
            return this;
        }

        public StringPlus AppendLine(string text)
        {
            _str.Append(text).Append("\r\n");
            return this;
        }

        #endregion

        #region 追加一行文本，前面加空格缩进，后面带回车换行。

        public StringPlus AppendSpace(int spaceNum, string text)
        {
            if (spaceNum > 0)
            {
                _str.Append('\t', spaceNum);
            }
            _str.Append(text);
            return this;
        }

        public StringPlus AppendSpaceLine(int spaceNum, string text)
        {
            if (spaceNum > 0)
            {
                _str.Append('\t', spaceNum);
            }
            _str.Append(text).Append("\r\n");
            return this;
        }

        public override string ToString()
        {
            return _str.ToString();
        }

        #endregion

        #region 删除字符

        public void DelLastComma()
        {
            if (_str.Length == 0)
            {
                return;
            }
            for (int i = _str.Length - 1; i >= 0; i--)
            {
                if (_str[i] == ',')
                {
                    _str.Length = i;
                    return;
                }
            }
        }

        public void DelLastChar(string strchar)
        {
            if (_str.Length == 0 || string.IsNullOrEmpty(strchar))
            {
                return;
            }
            int n = _str.ToString().LastIndexOf(strchar, StringComparison.Ordinal);
            if (n > 0)
            {
                _str.Length = n;
            }
        }

        public void Remove(int start, int count)
        {
            _str.Remove(start, count);
        }

        public void Clear()
        {
            _str.Clear();
        }

        #endregion

    }
}
