using System;
using System.Diagnostics;
using System.Linq;
using HDF.PInvoke;

namespace OpenTap.Hdf5;

internal sealed class H5Space : IDisposable, IH5Location
{
    internal readonly long _handle;
    long IH5Location.Handle => _handle;

    public H5Space()
    {
        _handle = H5S.create(H5S.class_t.SCALAR);
        Debug.Assert(_handle >= 0);
    }

    public H5Space(params ulong[] dims)
    {
        _handle = H5S.create_simple(dims.Length, dims, null);
        Debug.Assert(_handle >= 0);
    }

    public H5Space(params (ulong dims, ulong maxDims)[] ranks)
    {
        _handle = H5S.create_simple(ranks.Length, ranks.Select(r => r.dims).ToArray(),
            ranks.Select(r => r.maxDims).ToArray());
        Debug.Assert(_handle >= 0);
    }
    
    public void Dispose()
    {
        H5S.close(_handle);
    }
}