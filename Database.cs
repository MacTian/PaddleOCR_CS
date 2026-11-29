using System;

namespace CV_app
{
    internal class Database
    {
        public string getValue(string key)
        {
            AppParam_CCD parameter;
            if (!GlobalVar.ZAppParam_CCDs.TryGetValue(key, out parameter))
            {
                throw new InvalidOperationException(
                    "缺少应用参数：" + key + "。请运行数据库迁移或检查 app.cfg。");
            }

            return parameter.value ?? "";
        }

        public bool setValue(string key, string val)
        {
            AppParam_CCD parameter;
            if (GlobalVar.ZAppParam_CCDs.TryGetValue(key, out parameter))
            {
                parameter.value = val;
                return true;
            }

            int id = ZDatabase.Instance().EnsureParameter(key, val);
            parameter = new AppParam_CCD
            {
                id = id,
                name = key,
                ename = key,
                setting = "",
                note = "",
                type = "",
                tablename = "app_ccd",
                PersistValue = delegate(string table, string parameterId, string value)
                {
                    ZDatabase.Instance().UpdateValueById(table, parameterId, value);
                }
            };
            parameter.LoadValue(val ?? "");
            GlobalVar.ZAppParam_CCDs[key] = parameter;
            return true;
        }
    }
}
