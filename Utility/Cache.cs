using System;
using System.Collections.Generic;

namespace Maticsoft.Utility
{
    public class Cache
    {
        protected readonly Dictionary<object, object> _cache = new Dictionary<object, object>();
        protected readonly object _lockObj = new object();

        public int Count
        {
            get
            {
                lock (_lockObj)
                {
                    return _cache.Count;
                }
            }
        }

        public Cache()
        {
        }

        #region 获取指定键值的对象

        public virtual object GetObject(object key)
        {
            if (key == null)
            {
                return null;
            }

            lock (_lockObj)
            {
                object value;
                if (_cache.TryGetValue(key, out value))
                {
                    return value;
                }
                return null;
            }
        }

        #endregion

        #region 把对象按指定的键值保存到缓存中

        public void SaveCache(object key, object value)
        {
            if (key == null)
            {
                return;
            }

            lock (_lockObj)
            {
                if (!_cache.ContainsKey(key))
                {
                    _cache.Add(key, value);
                }
            }
        }

        protected virtual void SetCache(object key, object value)
        {
            SaveCache(key, value);
        }

        #endregion

        #region 在缓存中删除指定键值的对象

        public virtual void DelObject(object key)
        {
            if (key == null)
            {
                return;
            }

            lock (_lockObj)
            {
                _cache.Remove(key);
            }
        }

        #endregion

        #region 清除缓存中所有对象

        public virtual void Clear()
        {
            lock (_lockObj)
            {
                _cache.Clear();
            }
        }

        #endregion
    }
}
