using Microsoft.Data.SqlClient;
using System;

namespace Homework_4_20.Data
{
    public static class ReaderExtensions
    {
        public static T Get<T>(this SqlDataReader reader, string name)
        {
            object value = reader[name];
            if (value == DBNull.Value)
            {
                return default(T);
            }

            return (T)value;
        }
    }
}