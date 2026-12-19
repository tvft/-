using System;
using System.Data;
using System.Globalization;

namespace WindowsFormsApp1.Core
{
    public class FunctionParser
    {
        private readonly DataTable _table = new DataTable();
        private string _expression = "0";

        public void SetExpression(string expression)
        {
            _expression = expression
                .Replace("sin", "Sin")
                .Replace("cos", "Cos")
                .Replace("tan", "Tan")
                .Replace("exp", "Exp")
                .Replace("log", "Log")
                .Replace("sqrt", "Sqrt")
                .Replace("abs", "Abs")
                .Replace("pi", Math.PI.ToString(CultureInfo.InvariantCulture));
        }

        public double Evaluate(double x)
        {
            string expr = _expression.Replace("x",
                x.ToString(CultureInfo.InvariantCulture));
            try
            {
                object result = _table.Compute(expr, "");
                return Convert.ToDouble(result, CultureInfo.InvariantCulture);
            }
            catch { return double.NaN; }
        }
    }
}