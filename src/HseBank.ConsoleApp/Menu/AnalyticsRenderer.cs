using System;
using System.Collections.Generic;
using System.Linq;
using HseBank.Application.Services;
using HseBank.ConsoleApp.Menu;

namespace HseBank.ConsoleApp.Menu;

/// <summary>
/// Рендерер для красивого отображения аналитики в консоли.
/// </summary>
public static class AnalyticsRenderer
{
    public static void RenderFinancialHealthReport(
        FinancialHealthReport report)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("📊 ОТЧЕТ О ФИНАНСОВОМ ЗДОРОВЬЕ");

        ConsoleHelper.WriteLineWithColor(
            $"💰 Чистая стоимость: {report.NetWorth:C}", ConsoleColor.Green);
        ConsoleHelper.WriteLineWithColor(
            $"📈 Общие доходы: {report.TotalIncome:C}", ConsoleColor.Blue);
        ConsoleHelper.WriteLineWithColor(
            $"📉 Общие расходы: {report.TotalExpenses:C}", ConsoleColor.Red);
        ConsoleHelper.WriteLineWithColor(
            $"🎯 Норма сбережений: {report.SavingsRate:P1}",
            GetColorForSavingsRate(report.SavingsRate));
        ConsoleHelper.WriteLineWithColor(
            $"🛡️ Резервный фонд: {report.EmergencyFundMonths:F1} месяцев",
            GetColorForEmergencyFund(report.EmergencyFundMonths));
        ConsoleHelper.WriteLineWithColor(
            $"⭐ Оценка здоровья: {report.FinancialHealthScore:F1}/100",
            GetColorForHealthScore(report.FinancialHealthScore));

        ConsoleHelper.ShowSeparator();
        ConsoleHelper.WriteLineWithColor("💡 Рекомендации:",
                                         ConsoleColor.Yellow);

        foreach (var recommendation in report.Recommendations)
        {
            ConsoleHelper.WriteLineWithColor($"  • {recommendation}",
                                             ConsoleColor.White);
        }
    }

    public static void RenderCategoryAnalysis(CategoryAnalysisReport report)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("📈 АНАЛИЗ ПО КАТЕГОРИЯМ");

        ConsoleHelper.WriteLineWithColor($"🟢 Доходы: {report.TotalIncome:C}",
                                         ConsoleColor.Green);
        ConsoleHelper.WriteLineWithColor(
            $"🔴 Расходы: {report.TotalExpenses:C}", ConsoleColor.Red);
        ConsoleHelper.WriteLineWithColor(
            $"⚖️ Баланс: {(report.TotalIncome - report.TotalExpenses):C}",
            (report.TotalIncome - report.TotalExpenses) >= 0
                ? ConsoleColor.Green
                : ConsoleColor.Red);

        ConsoleHelper.ShowSeparator();

        // Доходы по категориям
        var incomeCategories = report.CategoryStatistics.Where(
            c => c.Type == Core.Enums.OperationType.Income);
        if (incomeCategories.Any())
        {
            ConsoleHelper.WriteLineWithColor("📥 ДОХОДЫ ПО КАТЕГОРИЯМ:",
                                             ConsoleColor.Cyan);
            RenderCategoryTable(incomeCategories);
        }

        // Расходы по категориям
        var expenseCategories = report.CategoryStatistics.Where(
            c => c.Type == Core.Enums.OperationType.Expense);
        if (expenseCategories.Any())
        {
            ConsoleHelper.WriteLineWithColor("📤 РАСХОДЫ ПО КАТЕГОРИЯМ:",
                                             ConsoleColor.Cyan);
            RenderCategoryTable(expenseCategories);
        }
    }

    public static void RenderDetectedTransfers(
        List<DetectedTransfer> transfers)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("🔄 ОБНАРУЖЕННЫЕ ПЕРЕВОДЫ");

        if (!transfers.Any())
        {
            ConsoleHelper.ShowInfo("Переводы не обнаружены");
            return;
        }

        foreach (var transfer in transfers.OrderByDescending(
                     t => t.Confidence))
        {
            var confidenceIcon = transfer.Confidence > 0.8 ? "🎯"
                                 : transfer.Confidence > 0.6 ? "⚠️"
                                                             : "❓";

            ConsoleHelper.WriteLineWithColor(
                $"{confidenceIcon} Перевод {transfer.Amount:C}",
                ConsoleColor.White);
            ConsoleHelper.WriteLineWithColor(
                $"   📅 {transfer.TransferDate:dd.MM.yyyy}", ConsoleColor.Gray);
            ConsoleHelper.WriteLineWithColor(
                $"   📉 Списание: {transfer.WithdrawalOperation.Description}",
                ConsoleColor.Red);
            ConsoleHelper.WriteLineWithColor(
                $"   📈 Зачисление: {transfer.DepositOperation.Description}",
                ConsoleColor.Green);
            ConsoleHelper.WriteLineWithColor(
                $"   🎯 Уверенность: {transfer.Confidence:P0}",
                ConsoleColor.Yellow);
            ConsoleHelper.ShowSeparator();
        }
    }

    public static void RenderFinancialForecast(FinancialForecast forecast)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader("🔮 ФИНАНСОВЫЙ ПРОГНОЗ");

        ConsoleHelper.WriteLineWithColor(
            $"📈 Прогнозируемый ежемесячный доход: {forecast.PredictedMonthlyIncome:C}",
            ConsoleColor.Green);
        ConsoleHelper.WriteLineWithColor(
            $"📉 Прогнозируемые ежемесячные расходы: {forecast.PredictedMonthlyExpenses:C}",
            ConsoleColor.Red);
        ConsoleHelper.WriteLineWithColor(
            $"💰 Прогнозируемые ежемесячные сбережения: {forecast.PredictedMonthlySavings:C}",
            forecast.PredictedMonthlySavings >= 0 ? ConsoleColor.Green
                                                  : ConsoleColor.Red);
        ConsoleHelper.WriteLineWithColor(
            $"📅 Период прогноза: {forecast.ForecastMonths} месяцев",
            ConsoleColor.Blue);

        if (forecast.SeasonalAdjustments.Any())
        {
            ConsoleHelper.ShowSeparator();
            ConsoleHelper.WriteLineWithColor("📊 Сезонные корректировки:",
                                             ConsoleColor.Yellow);

            foreach (var adjustment in forecast.SeasonalAdjustments.Take(6))
            {
                var color = adjustment.Key.Contains("доход")
                                ? ConsoleColor.Green
                                : ConsoleColor.Red;
                ConsoleHelper.WriteLineWithColor(
                    $"  {adjustment.Key}: {adjustment.Value:C}", color);
            }
        }
    }

    public static void RenderAsciiChart(string chartData, string title)
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.ShowHeader(title);
        Console.WriteLine(chartData);
    }

    private static void RenderCategoryTable(
        IEnumerable<CategoryStatistic> categories)
    {
        ConsoleHelper.WriteLineWithColor(
            $"{"Категория",-20} {"Сумма",-12} {"%",-6} {"Операций",-10} {"Среднее",-12}",
            ConsoleColor.Yellow);
        ConsoleHelper.WriteLineWithColor(new string('─', 70),
                                         ConsoleColor.Gray);

        foreach (var category in categories.Take(10))  // Показываем топ-10
        {
            var color = category.Type == Core.Enums.OperationType.Income
                            ? ConsoleColor.Green
                            : ConsoleColor.Red;
            ConsoleHelper.WriteLineWithColor(
                $"{category.CategoryName,-20} {category.TotalAmount,-12:C} {category.Percentage,-6:F1}% {category.OperationCount,-10} {category.AverageAmount,-12:C}",
                color);
        }

        if (categories.Count() > 10)
        {
            ConsoleHelper.WriteLineWithColor(
                $"... и еще {categories.Count() - 10} категорий",
                ConsoleColor.Gray);
        }

        Console.WriteLine();
    }

    private static ConsoleColor GetColorForSavingsRate(double rate)
    {
        return rate switch
        {
            >=
                0.2 => ConsoleColor.Green,
            >=
                0.1 => ConsoleColor.Yellow,
            >
                0 => ConsoleColor.Red,
            _ => ConsoleColor.DarkRed
        };
    }

    private static ConsoleColor GetColorForEmergencyFund(double months)
    {
        return months switch
        {
            >=
                6 => ConsoleColor.Green,
            >=
                3 => ConsoleColor.Yellow,
            >=
                1 => ConsoleColor.Red,
            _ => ConsoleColor.DarkRed
        };
    }

    private static ConsoleColor GetColorForHealthScore(double score)
    {
        return score switch
        {
            >=
                80 => ConsoleColor.Green,
            >=
                60 => ConsoleColor.Yellow,
            >=
                40 => ConsoleColor.Red,
            _ => ConsoleColor.DarkRed
        };
    }
}
