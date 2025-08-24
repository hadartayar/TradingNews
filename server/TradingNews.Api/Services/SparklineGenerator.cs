using System.Globalization;
using System.Text;

namespace TradingNews.Api.Services
{
    /// <summary>
    /// Builds a tiny sparkline as an SVG Data URI: "data:image/svg+xml;base64,...".
    /// </summary>
    public class SparklineGenerator
    {
        public string GenerateDataUri(IEnumerable<double> points, int width = 120, int height = 30, int pad = 2)
        {
            var list = points?.ToList() ?? new List<double>();
            if (list.Count == 0) list = new List<double> { 0, 0 };

            var min = list.Min();
            var max = list.Max();
            if (Math.Abs(max - min) < 1e-9) { max = min + 1; }

            double scaleX = (double)(width - 2 * pad) / Math.Max(1, list.Count - 1);
            double scaleY = (double)(height - 2 * pad) / (max - min);

            var sb = new StringBuilder();
            sb.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}' viewBox='0 0 {width} {height}'>");
            sb.Append($"<polyline fill='none' stroke='black' stroke-width='1' points='");
            for (int i = 0; i < list.Count; i++)
            {
                double x = pad + i * scaleX;
                double y = height - pad - (list[i] - min) * scaleY;
                sb.Append(x.ToString("0.##", CultureInfo.InvariantCulture));
                sb.Append(",");
                sb.Append(y.ToString("0.##", CultureInfo.InvariantCulture));
                if (i != list.Count - 1) sb.Append(" ");
            }
            sb.Append("' /></svg>");
            var b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
            return $"data:image/svg+xml;base64,{b64}";
        }

        /// <summary>
        /// Simple random-walk series as a visual placeholder.
        /// </summary>
        public IEnumerable<double> GenerateSyntheticSeries(int length = 24, double start = 100.0)
        {
            var r = new Random();
            double v = start;
            for (int i = 0; i < length; i++)
            {
                v += (r.NextDouble() - 0.5) * 2.0;
                yield return v;
            }
        }
    }
}
