using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Configuration;
using System.Data;
using System.Data.Common;

namespace Lexus.WebService.Stub.DataAccess.DataAccess
{
    public static class CommonUtil
    {
        #region 拡張メソッド

        /// <summary>
        /// DbCommand にパラメーターを追加する
        /// </summary>
        /// <param name="command">DbCommandインスタンス</param>
        /// <param name="parameterName">パラメーター名</param>
        /// <param name="value">パラメーター値</param>
        /// <returns>DbCommandオブジェクト</returns>
        public static DbParameter Add(this DbCommand command, string parameterName, object value)
        {
            DbParameter param = command.CreateParameter();
            param.ParameterName = parameterName;

            if (value == null)
            {
                param.Value = DBNull.Value;
            }
            else
            {
                param.Value = value;
            }
            command.Parameters.Add(param);
            return param;
        }

        #endregion
    }
}
