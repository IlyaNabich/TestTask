using System;
using System.Threading;

public static class Server
{
    public static void Main()
    {
        
    }
    private static int _count = 0;
    
    private static readonly ReaderWriterLockSlim _lock = new();
    
    public static int GetCount()
    {
        _lock.EnterReadLock(); // блокировка на чтение
        try
        {
            return _count;
        }
        finally
        {
            _lock.ExitReadLock(); // снимаем блокировку даже если будет ошибка в блоке трай 
        }
    }
    
    public static void AddToCount(int value)
    {
        _lock.EnterWriteLock(); 
        try
        {
            _count += value;
        }
        finally
        {
            _lock.ExitWriteLock(); // снимаем блокировку даже если будет ошибка в блоке трай
        }
    }
}