using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Html;

namespace Celestial.WebClient.Services.Extensions;

/// <summary>یک نقطه از نمودار: برچسب محور افقی و مقدار آن.</summary>
public sealed record ChartPoint(string Label, decimal Value);

/// <summary>یک بخش از نمودار دایره‌ای همراه با رنگ آن.</summary>
public sealed record ChartSlice(string Label, decimal Value, string Color);

/// <summary>
///     نمودارها در سمت سرور به‌صورت SVG ساخته می‌شوند. این کار وابستگی به کتابخانه‌ی
///     جاوااسکریپتی را حذف می‌کند، در حالت بدون اینترنت هم کار می‌کند و خروجی آن
///     برای چاپ و خواننده‌های صفحه هم قابل استفاده است.
/// </summary>
public static class AdminChartBuilder
{
    private const string Primary = "#2563eb";

    /// <summary>نمودار سطحی (خط + سطح زیر آن) برای روند ماهانه.</summary>
    public static IHtmlContent BuildAreaChart(IReadOnlyList<ChartPoint> points, int width = 760, int height = 240,
        string color = Primary)
    {
        if (points.Count == 0)
            return HtmlString.Empty;

        const int padLeft = 44;
        const int padRight = 12;
        const int padTop = 16;
        const int padBottom = 28;

        var plotWidth = width - padLeft - padRight;
        var plotHeight = height - padTop - padBottom;

        var max = points.Max(p => p.Value);
        var niceMax = NiceMax(max);

        var step = points.Count == 1 ? 0 : plotWidth / (double)(points.Count - 1);

        var coordinates = points.Select((point, index) =>
        {
            var x = padLeft + (points.Count == 1 ? plotWidth / 2.0 : index * step);
            var y = padTop + plotHeight - (double)(niceMax == 0 ? 0 : point.Value / niceMax) * plotHeight;
            return (x, y, point);
        }).ToList();

        var builder = new StringBuilder();
        var gradientId = $"adArea{Math.Abs(color.GetHashCode())}";

        builder.Append(CultureInfo.InvariantCulture,
            $"<svg class=\"ad-chart\" viewBox=\"0 0 {width} {height}\" role=\"img\" preserveAspectRatio=\"none\">");
        builder.Append(CultureInfo.InvariantCulture,
            $"<defs><linearGradient id=\"{gradientId}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\">" +
            $"<stop offset=\"0%\" stop-color=\"{color}\" stop-opacity=\".28\"/>" +
            $"<stop offset=\"100%\" stop-color=\"{color}\" stop-opacity=\"0\"/></linearGradient></defs>");

        // خطوط راهنمای افقی و مقیاس محور عمودی
        for (var line = 0; line <= 4; line++)
        {
            var y = padTop + plotHeight / 4.0 * line;
            var value = niceMax / 4 * (4 - line);

            builder.Append(CultureInfo.InvariantCulture,
                $"<line x1=\"{padLeft}\" y1=\"{y:0.##}\" x2=\"{width - padRight}\" y2=\"{y:0.##}\" stroke=\"#e6ecf5\" stroke-width=\"1\"/>");
            builder.Append(CultureInfo.InvariantCulture,
                $"<text x=\"{padLeft - 8}\" y=\"{y + 4:0.##}\" text-anchor=\"end\" font-size=\"10\" fill=\"#94a3b8\">{FormatShort(value)}</text>");
        }

        var area = new StringBuilder();
        var line2 = new StringBuilder();

        for (var index = 0; index < coordinates.Count; index++)
        {
            var (x, y, _) = coordinates[index];
            line2.Append(CultureInfo.InvariantCulture, $"{(index == 0 ? "M" : "L")}{x:0.##},{y:0.##} ");
        }

        area.Append(CultureInfo.InvariantCulture, $"M{coordinates[0].x:0.##},{padTop + plotHeight} ");
        foreach (var (x, y, _) in coordinates)
            area.Append(CultureInfo.InvariantCulture, $"L{x:0.##},{y:0.##} ");
        area.Append(CultureInfo.InvariantCulture,
            $"L{coordinates[^1].x:0.##},{padTop + plotHeight} Z");

        builder.Append(CultureInfo.InvariantCulture, $"<path d=\"{area}\" fill=\"url(#{gradientId})\"/>");
        builder.Append(CultureInfo.InvariantCulture,
            $"<path d=\"{line2.ToString().Trim()}\" fill=\"none\" stroke=\"{color}\" stroke-width=\"2.5\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");

        foreach (var (x, y, point) in coordinates)
        {
            builder.Append(CultureInfo.InvariantCulture,
                $"<circle cx=\"{x:0.##}\" cy=\"{y:0.##}\" r=\"3.5\" fill=\"#fff\" stroke=\"{color}\" stroke-width=\"2\"><title>{Escape(point.Label)}: {FormatShort(point.Value)}</title></circle>");
            builder.Append(CultureInfo.InvariantCulture,
                $"<text x=\"{x:0.##}\" y=\"{height - 8}\" text-anchor=\"middle\" font-size=\"10\" fill=\"#94a3b8\">{Escape(point.Label)}</text>");
        }

        builder.Append("</svg>");

        return new HtmlString(builder.ToString());
    }

    /// <summary>نمودار میله‌ای عمودی؛ برای مقایسه‌ی تعداد در دسته‌های مختلف.</summary>
    public static IHtmlContent BuildBarChart(IReadOnlyList<ChartSlice> bars, int width = 760, int height = 220)
    {
        if (bars.Count == 0)
            return HtmlString.Empty;

        const int padLeft = 44;
        const int padRight = 12;
        const int padTop = 16;
        const int padBottom = 30;

        var plotWidth = width - padLeft - padRight;
        var plotHeight = height - padTop - padBottom;
        var niceMax = NiceMax(bars.Max(b => b.Value));

        var slot = plotWidth / (double)bars.Count;
        var barWidth = Math.Min(42, slot * 0.55);

        var builder = new StringBuilder();
        builder.Append(CultureInfo.InvariantCulture,
            $"<svg class=\"ad-chart\" viewBox=\"0 0 {width} {height}\" role=\"img\" preserveAspectRatio=\"none\">");

        for (var line = 0; line <= 4; line++)
        {
            var y = padTop + plotHeight / 4.0 * line;
            var value = niceMax / 4 * (4 - line);

            builder.Append(CultureInfo.InvariantCulture,
                $"<line x1=\"{padLeft}\" y1=\"{y:0.##}\" x2=\"{width - padRight}\" y2=\"{y:0.##}\" stroke=\"#e6ecf5\" stroke-width=\"1\"/>");
            builder.Append(CultureInfo.InvariantCulture,
                $"<text x=\"{padLeft - 8}\" y=\"{y + 4:0.##}\" text-anchor=\"end\" font-size=\"10\" fill=\"#94a3b8\">{FormatShort(value)}</text>");
        }

        for (var index = 0; index < bars.Count; index++)
        {
            var bar = bars[index];
            var barHeight = (double)(niceMax == 0 ? 0 : bar.Value / niceMax) * plotHeight;
            var x = padLeft + slot * index + (slot - barWidth) / 2;
            var y = padTop + plotHeight - barHeight;

            builder.Append(CultureInfo.InvariantCulture,
                $"<rect x=\"{x:0.##}\" y=\"{y:0.##}\" width=\"{barWidth:0.##}\" height=\"{Math.Max(barHeight, 2):0.##}\" rx=\"6\" fill=\"{bar.Color}\"><title>{Escape(bar.Label)}: {FormatShort(bar.Value)}</title></rect>");
            builder.Append(CultureInfo.InvariantCulture,
                $"<text x=\"{x + barWidth / 2:0.##}\" y=\"{height - 10}\" text-anchor=\"middle\" font-size=\"10\" fill=\"#64748b\">{Escape(bar.Label)}</text>");
        }

        builder.Append("</svg>");

        return new HtmlString(builder.ToString());
    }

    /// <summary>نمودار دایره‌ای تودرتو (donut) برای سهم هر وضعیت.</summary>
    public static IHtmlContent BuildDonutChart(IReadOnlyList<ChartSlice> slices, int size = 190, int thickness = 26)
    {
        var total = slices.Sum(s => s.Value);

        if (total <= 0)
            return HtmlString.Empty;

        var radius = (size - thickness) / 2.0;
        var center = size / 2.0;
        var circumference = 2 * Math.PI * radius;

        var builder = new StringBuilder();
        builder.Append(CultureInfo.InvariantCulture,
            $"<svg class=\"ad-chart ad-chart-donut\" viewBox=\"0 0 {size} {size}\" width=\"{size}\" height=\"{size}\" role=\"img\">");

        var offset = 0.0;

        foreach (var slice in slices.Where(s => s.Value > 0))
        {
            var fraction = (double)slice.Value / (double)total;
            var length = fraction * circumference;

            builder.Append(CultureInfo.InvariantCulture,
                $"<circle cx=\"{center:0.##}\" cy=\"{center:0.##}\" r=\"{radius:0.##}\" fill=\"none\" " +
                $"stroke=\"{slice.Color}\" stroke-width=\"{thickness}\" " +
                $"stroke-dasharray=\"{length:0.##} {circumference - length:0.##}\" " +
                $"stroke-dashoffset=\"{-offset:0.##}\" transform=\"rotate(-90 {center:0.##} {center:0.##})\">" +
                $"<title>{Escape(slice.Label)}: {FormatShort(slice.Value)}</title></circle>");

            offset += length;
        }

        builder.Append(CultureInfo.InvariantCulture,
            $"<text x=\"{center:0.##}\" y=\"{center - 2:0.##}\" text-anchor=\"middle\" font-size=\"26\" font-weight=\"700\" fill=\"#0f172a\">{FormatShort(total)}</text>");

        builder.Append("</svg>");

        return new HtmlString(builder.ToString());
    }

    /// <summary>سقف محور عمودی را به عددی گرد و خوانا تبدیل می‌کند.</summary>
    private static decimal NiceMax(decimal max)
    {
        if (max <= 0) return 4;

        var magnitude = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)max)));
        var normalized = max / magnitude;

        var rounded = normalized switch
        {
            <= 1 => 1m,
            <= 2 => 2m,
            <= 4 => 4m,
            <= 5 => 5m,
            _ => 10m
        };

        return rounded * magnitude;
    }

    private static string FormatShort(decimal value)
    {
        return value switch
        {
            >= 1_000_000_000 => (value / 1_000_000_000).ToString("0.#", CultureInfo.InvariantCulture) + "B",
            >= 1_000_000 => (value / 1_000_000).ToString("0.#", CultureInfo.InvariantCulture) + "M",
            >= 1_000 => (value / 1_000).ToString("0.#", CultureInfo.InvariantCulture) + "K",
            _ => value.ToString("0.##", CultureInfo.InvariantCulture)
        };
    }

    private static string Escape(string value)
    {
        return System.Net.WebUtility.HtmlEncode(value);
    }
}
