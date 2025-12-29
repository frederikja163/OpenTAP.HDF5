using System;
using System.Diagnostics;
using System.IO;
using HDF.PInvoke;

namespace OpenTap.Hdf5;

internal sealed class H5File : IDisposable, IH5Location
{
    private readonly long _handle;
    long IH5Location.Handle => _handle;

    public H5File(string path)
    {
        DirectoryInfo directoryInfo = new DirectoryInfo(path)?.Parent ?? throw new ArgumentException("Path cannot be root directory!");
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }
        
        _handle = H5F.create(path, H5F.ACC_TRUNC);
        Debug.Assert(_handle != 0);
    }
    
    public void Dispose()
    {
        H5F.close(_handle);
    }
}