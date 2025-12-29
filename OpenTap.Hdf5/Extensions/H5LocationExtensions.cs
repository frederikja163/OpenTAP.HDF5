using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using HDF.PInvoke;

namespace OpenTap.Hdf5.Extensions;

internal static class H5LocationExtensions
{
    public static long GetLocation<T>(this T loc)
        where T : IH5Location
    {
        return loc.Handle;
    }
    
    public static unsafe void SetAttribute(this IH5Location loc, string name, string value)
    {
        
        using H5Type type = H5Type.CreateFixedLengthString(value);
        using H5Space space = new H5Space();
        long handle = H5A.create(loc.Handle, name, type.GetLocation(), space.GetLocation(), H5P.DEFAULT, H5P.DEFAULT);
        Debug.Assert(handle >= 0);
        try
        {
            int count = Encoding.UTF8.GetByteCount(value);
            Span<byte> data = stackalloc byte[count + 1];
            Encoding.UTF8.GetBytes(value, data);
            data[^1] = 0;
            fixed (byte* ptr = data)
            {
                H5A.write(handle, type.GetLocation(), (IntPtr)ptr);
            }
        }
        finally
        {
            H5A.close(handle);

        }
    }

    public static void SetAttributes(this IH5Location loc, Dictionary<string, string> parameters)
    {
        foreach ((string key, string value) in parameters)
        {
            loc.SetAttribute(key, value);
        }
    }
}