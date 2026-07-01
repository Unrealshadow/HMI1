using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace HMI.Scripts.Core
{
    /// <summary>
    /// Base class implementing Unity UI Toolkit's INotifyBindablePropertyChanged.
    /// This tells Unity's binding system exactly when a value changes, eliminating frame polling.
    /// </summary>
    public abstract class ObservableObject : INotifyBindablePropertyChanged
    {
        // Unity UI Toolkit's native binding event
        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

        protected bool SetProperty<T>(
            ref T backingStore, 
            T value, 
            [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
            {
                return false;
            }

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(propertyName));
        }
    }
}
