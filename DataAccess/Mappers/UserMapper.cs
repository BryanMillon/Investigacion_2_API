using DataAccess.Dao;
using DataAccess.Mappers.Interfaces;
using DTO;

namespace DataAccess.Mappers
{
    public class UserMapper : IObjectMapper, ICrudStatements
    {
        public BaseClass BuildObject(Dictionary<string, object> row)
        {
            return new User
            {
                Id = int.Parse(row["UserId"].ToString()!),
                UserName = row["UserName"].ToString()!,
                Password = row["Password"].ToString()!,
                FullName = row["FullName"].ToString()!,
                Email = row["Email"].ToString()!,
                Role = row["Role"].ToString()!,
                IsActive = (bool)row["IsActive"]
            };
        }

        public List<BaseClass> BuildObjects(List<Dictionary<string, object>> rows)
        {
            var results = new List<BaseClass>();
            foreach (var item in rows)
                results.Add(BuildObject(item));
            return results;
        }

        public SqlOperation GetRetrieveByCredentials(string userName, string password)
        {
            var op = new SqlOperation
            {
                ProcedureName = "SP_GET_USER_BY_CREDENTIALS"
            };
            op.AddVarcharParam("UserName", userName);
            op.AddVarcharParam("Password", password);
            return op;
        }

      
        public SqlOperation GetCreateStatement(BaseClass dto) => throw new NotImplementedException();
        public SqlOperation GetDeleteStatement(BaseClass dto) => throw new NotImplementedException();
        public SqlOperation GetRetrieveAllStatement() => throw new NotImplementedException();
        public SqlOperation GetRetrieveByIdStatement(int pId) => throw new NotImplementedException();
        public SqlOperation GetUpdateStatement(BaseClass dto) => throw new NotImplementedException();
    }
}