using System;
using System.Text;
using HDF.PInvoke;

namespace OpenTap.Hdf5;

internal sealed class H5Type : IDisposable, IH5Location
{
    internal readonly long _handle;
    long IH5Location.Handle => _handle;

    private H5Type(long type)
    {
        _handle = H5T.copy(type);
    }

    public static H5Type Create<T>()
    {
        if (typeof(T) == typeof(string))
        {
            H5Type strType = new H5Type(H5T.C_S1);
            strType.SetCharSet(H5T.cset_t.UTF8);
            strType.SetVarSize();
            return strType;
        }

        return new H5Type(GetBaseType(default(T)));
    }

    public static H5Type CreateFixedLengthString(string str)
    {
        H5Type type = new H5Type(H5T.C_S1);
        type.SetCharSet(H5T.cset_t.UTF8);
        int byteCount = Encoding.UTF8.GetByteCount(str) + 1;
        type.SetSize(byteCount);
        type.SetStrPad(H5T.str_t.NULLTERM);

        return type;
    }

    private static long GetBaseType<T>(T value = default(T))
    {
        return value switch
        {
            int => H5T.NATIVE_INT32,
            uint => H5T.NATIVE_UINT32,
            float => H5T.NATIVE_FLOAT,
            double => H5T.NATIVE_DOUBLE,
            short => H5T.NATIVE_INT16,
            byte => H5T.NATIVE_UINT8,
            long => H5T.NATIVE_INT64,
            ushort => H5T.NATIVE_UINT16,
            sbyte => H5T.NATIVE_INT8,
            ulong => H5T.NATIVE_UINT64,
            _ => throw new NotSupportedException(
                $"Value of type {typeof(T).FullName} is not supported as an HDF5 type!"),
        };
    }

    public void SetSize(long length)
    {
        H5T.set_size(_handle, (nint)length);
    }

    public void SetVarSize()
    {
        SetSize(H5T.VARIABLE);
    }

    public void SetCharSet(H5T.cset_t charset)
    {
        H5T.set_cset(_handle, charset);
    }

    public void SetStrPad(H5T.str_t pad)
    {
        H5T.set_strpad(_handle, pad);
    }
    
    public void Dispose()
    {
        H5T.close(_handle);
    }
}