namespace TableAPI.Models
{
    public class FunctionBuilderRequest
    {
        public string FunctionName { get; set; }

        public string Schema { get; set; } = "public";

        public string BaseTable { get; set; }

        public string BaseAlias { get; set; }

        public List<string> Columns { get; set; }

        public List<JoinRequest> Joins { get; set; }

        public List<WhereCondition> WhereConditions { get; set; }

        public List<OrderBy> OrderBy { get; set; }

        public List<string> GroupBy { get; set; }

        public int? Limit { get; set; }
    }

    public class JoinRequest
    {
        public string JoinType { get; set; }
        public string Table { get; set; }
        public string Alias { get; set; }

        public string LeftColumn { get; set; }
        public string RightColumn { get; set; }
    }

    public class WhereCondition
    {
        public string Column { get; set; }
        public string Operator { get; set; }
        public string Value { get; set; }
    }

    public class OrderBy
    {
        public string Column { get; set; }
        public string Direction { get; set; }
    }
}