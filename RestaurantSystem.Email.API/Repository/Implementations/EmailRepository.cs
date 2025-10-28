using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Email.API.Data;
using RestaurantSystem.Email.API.DTO;
using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Repository
{
    public class EmailRepository(DBMasterContext context) : IEmailRepository
    {
        public Task<int> ChangeStatus(ChangeEmailStatusDTO dto)
        {
            List<SqlParameter> sqlParameters = [
                    new ("@EmailID" , SqlDbType.BigInt) {Value = dto.EmailID},
                    new ("@Status", SqlDbType.TinyInt) { Value = dto.Status },
                    new ("@ErrorMsg", SqlDbType.NVarChar)     {  Value = dto.ErrorMsg ?? (object)DBNull.Value   }
                ];

            return context
                    .Database
                     .ExecuteSqlRawAsync("EXEC Srv_Change_UnsentEmailsStatus @EmailID, @Status , @ErrorMsg", [.. sqlParameters]);
        }

        public Task<int> Create(CreateEmailDTO dto)
        {
            List<SqlParameter> sqlParameters = [
                        new SqlParameter("@SourceUserID", SqlDbType.BigInt) { Value = dto.SourceUserID },
                        new SqlParameter("@DestinationUserID", SqlDbType.BigInt) { Value = dto.DestinationUserID },
                        new SqlParameter("@EmailTo", SqlDbType.VarChar, 255) { Value = dto.EmailTo },
                        new SqlParameter("@Subject", SqlDbType.NVarChar, 255)
                        {
                            Value = dto.Subject ??(object) DBNull.Value
                        },
                        new SqlParameter("@Body", SqlDbType.Text)
                        {
                            Value = dto.Body ?? (object)DBNull.Value
                        }
                ];

            return context
                 .Database
                  .ExecuteSqlRawAsync("EXEC Srv_Create_Email @SourceUserID, @DestinationUserID, @EmailTo, @Subject, @Body", [.. sqlParameters]);
        }

        public async Task CreateMultiple(List<CreateEmailDTO> list)
        {
            try
            {
                using var connection = context.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "Srv_Create_Email_Batch"; // Your stored procedure name
                command.CommandType = CommandType.StoredProcedure;

                // Create DataTable matching the TVP structure
                var dt = new DataTable();
                dt.Columns.Add("SourceUserID", typeof(long));
                dt.Columns.Add("DestinationUserID", typeof(long));
                dt.Columns.Add("EmailTo", typeof(string));
                dt.Columns.Add("Subject", typeof(string));
                dt.Columns.Add("Body", typeof(string)); // Use string for TEXT type

                foreach (var email in list)
                {
                    dt.Rows.Add(email.SourceUserID, email.DestinationUserID, email.EmailTo, email.Subject, email.Body);
                }

                // Add table-valued parameter
                var param = new SqlParameter("@Emails", SqlDbType.Structured)
                {
                    TypeName = "EmailInsertTableType", // Match the table type in SQL
                    Value = dt
                };

                command.Parameters.Add(param);

                await command.ExecuteNonQueryAsync();
            }
            catch
            {
                throw;
            }
        }

        public Task<List<GetEmailModel>> GetUnSentList()
        {
            return context.Set<GetEmailModel>().FromSqlRaw("EXEC Srv_Get_UnsentEmails").ToListAsync();
        }
    }
}