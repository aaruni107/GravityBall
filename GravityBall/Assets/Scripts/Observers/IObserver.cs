using UnityEngine;

public interface IObserver
{
     void OnObserved(params object[] args);
}

