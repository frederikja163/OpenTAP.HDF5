using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using HDF.PInvoke;
using OpenTap.Hdf5.Extensions;

namespace OpenTap.Hdf5;

internal sealed class H5Group : IDisposable, IH5Location
{
    internal readonly long _handle;
    long IH5Location.Handle => _handle;
    private int _dataspaces;

    public H5Group(IH5Location location, string name)
    {
        _handle = H5G.create(location.Handle, name);
        Debug.Assert(_handle != 0);
    }

    public unsafe void AddColumns(string name, Array[] values)
    {
        long dataset = -1;
        
        using H5Type type = H5Type.Create<string>();
        int rows = values.Max(a => a.Length);
        int columns = values.Length;
        using H5Space space = new H5Space((ulong)rows, (ulong)columns);

        string[] strings = new string[rows * columns];
        Span<IntPtr> ptrs = new IntPtr[strings.Length];
        for (int c = 0; c < columns; c++)
        {
            Array col = values[c];
            for (int r = 0; r < rows; r++)
            {
                int index = r * columns + c;
                string str = r >= col.Length ? "" : col.GetValue(r)?.ToString() ?? "";
                strings[index] = str;
                IntPtr ptr = Marshal.StringToCoTaskMemUTF8(str);
                ptrs[index] = ptr;
            }
        }
        try
        {
            dataset = H5D.create(_handle, name, type.GetLocation(), space.GetLocation());
            Debug.Assert(dataset >= 0);

            fixed (IntPtr* ptr = ptrs)
            {
                H5D.write(dataset, type.GetLocation(), H5S.ALL, H5S.ALL, H5P.DEFAULT, (IntPtr)ptr);
            }
        }
        finally
        {
            if (dataset != -1) H5D.close(dataset);

            foreach (IntPtr ptr in ptrs)
            {
                Marshal.FreeCoTaskMem(ptr);
            }
        }
    }
    
    public void Dispose()
    {
        H5G.close(_handle);
    }
}