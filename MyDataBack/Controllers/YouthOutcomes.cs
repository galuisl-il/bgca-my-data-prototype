using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AspNetCore.Mvc;

namespace MyDataBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YouthOutcomes : ControllerBase
    {
        private readonly string connString;

        public YouthOutcomes(IConfiguration configuration)
        {
            connString = configuration.GetConnectionString("YouthOutcomesModel");
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var results = new List<Dictionary<string, object>>();

            try
            {
                using (var conn = new AdomdConnection(connString))
                {
                    conn.Open();

                    using var command = new AdomdCommand(@"
                        with
	                        member [void] as 0
                        select
	                        [void] on columns,
	                        [vw_Dim_YS_Org].[OrgGlobalId].[OrgGlobalId] * [vw_Dim_YS_Org].[OrgName].[OrgName] on rows
                        from [Model]
                        where [vw_Dim_YS_Org].[Year].&[2025]
                    ", conn);
                    using var reader = command.ExecuteReader();
                    {
                        while (reader.Read())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                var namePart = reader.GetName(i).Split(".").Skip(2).FirstOrDefault();

                                if (!string.IsNullOrEmpty(namePart))
                                {
                                    namePart = namePart.Replace("[", string.Empty).Replace("]", string.Empty);
                                    namePart = char.ToLowerInvariant(namePart[0]) + namePart.Substring(1);

                                    row[namePart] = reader.GetValue(i);
                                }
                                else
                                {
                                    row[reader.GetName(i)] = reader.GetValue(i);
                                }
                            }

                            results.Add(row);
                        }
                    }
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}