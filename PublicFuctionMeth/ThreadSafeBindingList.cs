using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PublicFuctionMeth
{
    public class ThreadSafeBindingList<T> : BindingList<T>
    {
        private readonly SynchronizationContext _uiContext;

        public ThreadSafeBindingList(SynchronizationContext uiContext)
        {
            _uiContext = uiContext;
        }
       
        protected override void RemoveItem(int index)
        {
            if (_uiContext != null && _uiContext != SynchronizationContext.Current)
            {
                _uiContext.Send(_ => base.RemoveItem(index), null);
            }
            else
            {
                base.RemoveItem(index);
            }
        }
        protected override void ClearItems()
        {
            if (_uiContext != null && _uiContext != SynchronizationContext.Current)
            {
                _uiContext.Send(_ => base.ClearItems(), null);
            }
            else
            {
                base.ClearItems();
            }
        }

 
        public void Add(T obj)
        {
            if (_uiContext != null && _uiContext != SynchronizationContext.Current)
            {
                _uiContext.Send(_ => base.Add(obj), null);
            }
            else
            {
                base.Add(obj);
            }
        }
        public void RemoveAt(int index)
        {
            if (_uiContext != null && _uiContext != SynchronizationContext.Current)
            {
                _uiContext.Send(_ => base.RemoveAt(index), null);
            }
            else
            {
                base.RemoveAt(index);
            }
        }
        public void Clear()
        {
            if (_uiContext != null && _uiContext != SynchronizationContext.Current)
            {
                _uiContext.Send(_ => base.Clear(), null);
            }
            else
            {
                base.Clear();
            }
        }
    }

}
