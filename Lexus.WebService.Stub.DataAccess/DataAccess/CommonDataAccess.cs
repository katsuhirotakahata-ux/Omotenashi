using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.WebService.Stub.DataAccess.DataAccess
{
    public class CommonDataAccess : BaseDataAccess
    {
        public CommonDataAccess(string tkaisyaTaype)
            : base(tkaisyaTaype)
        { 
        
        }

        public CommonDataAccess(string dbUserId, string dbPassWord, string instanceName)
            : base(dbUserId, dbPassWord, instanceName)
        {

        }

        public DataTable GetGateCameraList(string kaisyaCode, string tenpoCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT TRIM(CD_GCAMERA) AS CD_GCAMERA  ");
                sql.AppendLine("      , MJ_GCAMERANM  ");
                sql.AppendLine("      , NO_DISPODR AS NO_DISPODR  ");
                sql.AppendLine("   FROM TVWL201M  ");
                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA  ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO  ");
                sql.AppendLine("  ORDER BY NO_DISPODR  ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCode);
                command.Add(":CD_TENPO", tenpoCode.PadRight(3, ' '));

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        public DataTable GetRaitenMokutekiList(string kaisyaCode, string tenpoCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_MOKUTEKI");
                sql.AppendLine("     , MJ_MOKUTEKI");
                sql.AppendLine("  FROM TVWL221M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND MJ_WRSIYO = :MJ_WRSIYO");
                sql.AppendLine("   AND MJ_SIYO = :MJ_SIYO");
                sql.AppendLine(" ORDER BY CD_MOKUTEKI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCode);
                command.Add(":CD_TENPO", tenpoCode.PadRight(3, ' '));
                command.Add(":MJ_WRSIYO", "1");
                command.Add(":MJ_SIYO", "1");

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        public DataTable GetRaitenTutiList(string kaisyaCode, string tenpoCode)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T1.CD_RTT");
                sql.AppendLine("  FROM TVWL225T T1");
                sql.AppendLine(" WHERE T1.DT_KENTI >= TRUNC(SYSDATE)");
                sql.AppendLine("   AND T1.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND T1.CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND T1.CD_UKEST IN('00', '10', '20')");
                sql.AppendLine(" ORDER BY T1.CD_RTT");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCode);
                command.Add(":CD_TENPO", tenpoCode.PadRight(3, ' '));

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }
    }
}
