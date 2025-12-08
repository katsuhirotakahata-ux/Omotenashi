using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.WebService.Stub.DataAccess.DataAccess
{
    public class BaseDataAccess
    {
        protected DbConnection _connection;
        private DbDataAdapter _adapter;

        public BaseDataAccess(string tenpoCode)
        {
            string conStrName = "";
            switch (tenpoCode)
            {
                case "108":
                    conStrName = "TakaConnectionString";
                    break;
                case "77":
                    conStrName = "HosiConnectionString";
                    break;
                case "50":
                    conStrName = "KasiConnectionString";
                    break;
                default:
                    conStrName = "TakaConnectionString";
                    break;
            }

            System.Configuration.ConnectionStringSettings settings = System.Configuration.ConfigurationManager.ConnectionStrings[conStrName];
            DbProviderFactory factory = DbProviderFactories.GetFactory(settings.ProviderName);
            _connection = factory.CreateConnection();
            _connection.ConnectionString = settings.ConnectionString;
        }

        public BaseDataAccess(string dbUserId, string dbPassWord, string instanceName)
        {
            string conStrName = "Data Source=" + instanceName + ";Persist Security Info=True;User ID=" + dbUserId + ";Password=" + dbPassWord + ";Unicode=True";

            ConnectionStringSettings css = new ConnectionStringSettings
            {
                ConnectionString = conStrName,
                ProviderName = "System.Data.OracleClient"
            };
            DbProviderFactory factory = DbProviderFactories.GetFactory(css.ProviderName);
            _connection = factory.CreateConnection();
            _connection.ConnectionString = css.ConnectionString;
        }

        public DbConnection Connection
        {
            get
            {
                return _connection;
            }
        }

        /// <summary>
        /// データアダプターを取得または設定します。
        /// </summary>
        protected DbDataAdapter Adapter
        {
            get
            {
                if (_adapter == null)
                {
                    // データアダプターを初期化する
                    string providerName = this.Connection.GetType().Namespace;
                    DbProviderFactory factory = DbProviderFactories.GetFactory(providerName);
                    _adapter = factory.CreateDataAdapter();
                }
                return _adapter;
            }
            set
            {
                _adapter = value;
            }
        }

        /// <summary>
        /// 検索コマンドを実行してデータテーブルにセットする
        /// </summary>
        /// <param name="dt">データテーブル</param>
        /// <param name="selectCmd">検索コマンド</param>
        /// <returns>データ件数</returns>
        protected int Fill(DataTable dt, DbCommand selectCmd)
        {
            this.Adapter.SelectCommand = selectCmd;
            return this.Adapter.Fill(dt);
        }
    }
}
