using Newtonsoft.Json;
using Npgsql;
using System.Data;
using TableAPI.Interface;
using TableAPI.Models;

namespace TableAPI.DAL
{
    public class FormDAL : IFormDAL
    {
        private readonly IDbExecutor _db;

        public FormDAL(IDbExecutor db)
        {
            _db = db;
        }

        // ================= CREATE FORM =================

        public async Task<int> CreateForm(FormModel model)
        {
            var result = await _db.ExecuteScalarAsync(
                @"INSERT INTO tbl_forms
                  (form_name,description)
                  VALUES(@name,@desc)
                  RETURNING form_id",
                CommandType.Text,
                new List<NpgsqlParameter>
                {
                    new("@name", model.FormName),
                    new("@desc", model.Description ?? "")
                });

            return Convert.ToInt32(result);
        }

        // ================= SAVE FORM LAYOUT =================

        public async Task SaveFormLayout(FormLayoutRequest request)
        {
            foreach (var section in request.Sections)
            {
                var sectionId = Convert.ToInt32(
                    await _db.ExecuteScalarAsync(
                        @"INSERT INTO tbl_form_sections
                          (form_id,section_title,section_order)
                          VALUES(@form,@title,@order)
                          RETURNING section_id",
                        CommandType.Text,
                        new List<NpgsqlParameter>
                        {
                            new("@form", request.FormId),
                            new("@title", section.Title ?? ""),
                            new("@order", section.SectionOrder)
                        }));

                foreach (var row in section.Rows)
                {
                    var rowId = Convert.ToInt32(
                        await _db.ExecuteScalarAsync(
                            @"INSERT INTO tbl_form_rows
                              (section_id,column_count,row_order)
                              VALUES(@sec,@col,@order)
                              RETURNING row_id",
                            CommandType.Text,
                            new List<NpgsqlParameter>
                            {
                                new("@sec", sectionId),
                                new("@col", row.ColumnCount),
                                new("@order", row.RowOrder)
                            }));

                    foreach (var field in row.Fields)
                    {
                        string? optionsJson =
                            field.Options != null
                            ? JsonConvert.SerializeObject(field.Options)
                            : null;

                        string? validationsJson =
                            field.Validations != null
                            ? JsonConvert.SerializeObject(field.Validations)
                            : null;

                        await _db.ExecuteNonQueryAsync(
                        @"INSERT INTO tbl_form_fields
                        (form_id,row_id,label,
                         field_type,placeholder,
                         is_required,field_order,
                         options,validations)
                        VALUES
                        (@form,@row,@label,
                         @type,@placeholder,
                         @req,@order,
                         @opt::jsonb,@val::jsonb)",
                        CommandType.Text,
                        new List<NpgsqlParameter>
                        {
                            new("@form", request.FormId),
                            new("@row", rowId),
                            new("@label", field.Label ?? ""),
                            new("@type", field.FieldType ?? ""),
                            new("@placeholder", field.Placeholder ?? ""),
                            new("@req", field.IsRequired),
                            new("@order", field.FieldOrder),
                            new("@opt", (object?)optionsJson ?? DBNull.Value),
                            new("@val", (object?)validationsJson ?? DBNull.Value)
                        });
                    }
                }
            }
        }

        // ================= GET FORM =================

        public async Task<FormDetailResponse?> GetFormById(int formId)
        {
            var response = new FormDetailResponse();

            var formTable = await _db.ExecuteDataTableAsync(
                @"SELECT * FROM tbl_forms
                  WHERE form_id=@id",
                CommandType.Text,
                new List<NpgsqlParameter>
                {
                    new("@id", formId)
                });

            if (formTable.Rows.Count == 0)
                return null;

            var formRow = formTable.Rows[0];

            response.FormId = Convert.ToInt32(formRow["form_id"]);
            response.FormName = formRow["form_name"]?.ToString();
            response.Description = formRow["description"]?.ToString();
            response.Sections = new List<SectionModel>();

            // ================= SECTIONS =================

            var sectionTable = await _db.ExecuteDataTableAsync(
                @"SELECT * FROM tbl_form_sections
                  WHERE form_id=@id
                  ORDER BY section_order",
                CommandType.Text,
                new List<NpgsqlParameter>
                {
                    new("@id", formId)
                });

            foreach (DataRow sec in sectionTable.Rows)
            {
                var section = new SectionModel
                {
                    Title = sec["section_title"]?.ToString(),
                    SectionOrder = Convert.ToInt32(sec["section_order"]),
                    Rows = new List<RowModel>()
                };

                int sectionId = Convert.ToInt32(sec["section_id"]);

                // ================= ROWS =================

                var rowTable = await _db.ExecuteDataTableAsync(
                    @"SELECT * FROM tbl_form_rows
                      WHERE section_id=@sid
                      ORDER BY row_order",
                    CommandType.Text,
                    new List<NpgsqlParameter>
                    {
                        new("@sid", sectionId)
                    });

                foreach (DataRow rw in rowTable.Rows)
                {
                    var row = new RowModel
                    {
                        ColumnCount = Convert.ToInt32(rw["column_count"]),
                        RowOrder = Convert.ToInt32(rw["row_order"]),
                        Fields = new List<FieldModel>()
                    };

                    int rowId = Convert.ToInt32(rw["row_id"]);

                    // ================= FIELDS =================

                    var fieldTable = await _db.ExecuteDataTableAsync(
                        @"SELECT * FROM tbl_form_fields
                          WHERE row_id=@rid
                          ORDER BY field_order",
                        CommandType.Text,
                        new List<NpgsqlParameter>
                        {
                            new("@rid", rowId)
                        });

                    foreach (DataRow fd in fieldTable.Rows)
                    {
                        var field = new FieldModel
                        {
                            FieldId = Convert.ToInt32(fd["field_id"]),
                            Label = fd["label"]?.ToString(),
                            FieldType = fd["field_type"]?.ToString(),
                            Placeholder = fd["placeholder"]?.ToString(),
                            IsRequired = Convert.ToBoolean(fd["is_required"]),
                            FieldOrder = Convert.ToInt32(fd["field_order"])
                        };

                        // OPTIONS JSON
                        if (fd["options"] != DBNull.Value)
                        {
                            field.Options =
                                JsonConvert.DeserializeObject<List<string>>(
                                fd["options"].ToString()!);
                        }

                        // VALIDATIONS JSON
                        if (fd["validations"] != DBNull.Value)
                        {
                            field.Validations =
                                JsonConvert.DeserializeObject<Dictionary<string, object>>(
                                fd["validations"].ToString()!);
                        }

                        row.Fields.Add(field);
                    }

                    section.Rows.Add(row);
                }

                response.Sections.Add(section);
            }

            return response;
        }
    }
}