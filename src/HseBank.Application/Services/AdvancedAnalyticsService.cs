using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Interfaces;

namespace HseBank.Application.Services;

/// <summary>
/// Сервис расширенной аналитики с графиками, предсказаниями и визуализацией.
/// </summary>
public class AdvancedAnalyticsService
{
    private readonly IAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;
    private readonly ICategoryRepository _categoryRepository;

    public AdvancedAnalyticsService(IAccountRepository accountRepository,
                                    IOperationRepository operationRepository,
                                    ICategoryRepository categoryRepository)
    {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// Анализ финансового здоровья.
    /// </summary>
    public async Task<FinancialHealthReport> GetFinancialHealthReportAsync(Guid? accountId = null)
    {
        var operations = await GetFilteredOperationsAsync(accountId);
        var accounts = await GetFilteredAccountsAsync(accountId);

        var totalIncome = operations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount);

        var totalExpenses = operations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount);

        var savingsRate = totalIncome > 0 ? (double)((totalIncome - totalExpenses) / totalIncome) : 0;
        var emergencyFundMonths =
            totalExpenses > 0 ? (double)(accounts.Sum(a => a.Balance) / totalExpenses * 30) : 0;

        return new FinancialHealthReport
        {
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            NetWorth = accounts.Sum(a => a.Balance),
            SavingsRate = savingsRate,
            EmergencyFundMonths = emergencyFundMonths,
            FinancialHealthScore = CalculateHealthScore(savingsRate, emergencyFundMonths),
            Recommendations = GenerateRecommendations(savingsRate, emergencyFundMonths)
        };
    }

    /// <summary>
    /// Обнаружение переводов между счетами.
    /// </summary>
    public async Task<List<DetectedTransfer>> DetectTransfersAsync(DateTime startDate,
                                                                   DateTime endDate)
    {
        var operations = (await _operationRepository.GetByDateRangeAsync(startDate, endDate))
                             .OrderBy(o => o.Date)
                             .ToList();

        var transfers = new List<DetectedTransfer>();

        for (int i = 0; i < operations.Count; i++)
        {
            var current = operations[i];

            // Ищем парные операции в пределах 1 дня
            var potentialMatches =
                operations
                    .Where(o => o.Id != current.Id && Math.Abs((o.Date - current.Date).TotalDays) <= 1 &&
                                o.Amount == current.Amount && o.Type != current.Type)
                    .ToList();

            foreach (var match in potentialMatches)
            {
                // Проверяем, не являются ли это переводом
                if (IsLikelyTransfer(current, match))
                {
                    transfers.Add(new DetectedTransfer
                    {
                        WithdrawalOperation = current.Type == OperationType.Expense ? current : match,
                        DepositOperation = current.Type == OperationType.Income ? current : match,
                        Amount = current.Amount,
                        TransferDate = current.Date,
                        Confidence = CalculateTransferConfidence(current, match)
                    });
                }
            }
        }

        return transfers
            .DistinctBy(t => new {
                WithdrawalId = t.WithdrawalOperation?.Id,
                DepositId = t.DepositOperation?.Id
            })
            .ToList();
    }

    /// <summary>
    /// Анализ расходов по категориям с визуализацией.
    /// </summary>
    public async Task<CategoryAnalysisReport> GetCategoryAnalysisAsync(DateTime startDate,
                                                                       DateTime endDate,
                                                                       Guid? accountId = null)
    {
        var operations = await GetFilteredOperationsAsync(accountId);
        var categories = await _categoryRepository.GetAllAsync();

        var periodOperations = operations.Where(o => o.Date >= startDate && o.Date <= endDate).ToList();

        var categoryStats =
            periodOperations.Where(o => o.CategoryId.HasValue)
                .GroupBy(o => o.CategoryId!.Value)  // Явно указываем, что значение не null
                .Select(g => new CategoryStatistic
                {
                    CategoryId = g.Key,
                    CategoryName = categories.FirstOrDefault(c => c.Id == g.Key)?.Name ?? "Неизвестно",
                    TotalAmount = g.Sum(o => o.Amount),
                    OperationCount = g.Count(),
                    AverageAmount = g.Average(o => o.Amount),
                    Type = g.First().Type,
                    Percentage = (double)(g.Sum(o => o.Amount) /
                                        periodOperations.Where(o => o.Type == g.First().Type)
                                            .Sum(o => o.Amount) *
                                        100)
                })
                .OrderByDescending(c => c.TotalAmount)
                .ToList();

        return new CategoryAnalysisReport
        {
            Period = new DateRange(startDate, endDate),
            CategoryStatistics = categoryStats,
            TotalIncome = periodOperations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount),
            TotalExpenses =
              periodOperations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount)
        };
    }

    /// <summary>
    /// Прогнозирование будущих расходов и доходов.
    /// </summary>
    public async Task<FinancialForecast> GetFinancialForecastAsync(int monthsToPredict = 6)
    {
        var operations = await _operationRepository.GetAllAsync();
        var lastYear = operations.Where(o => o.Date >= DateTime.Now.AddYears(-1));

        // Простой прогноз на основе средних значений
        var monthlyIncome = lastYear.Where(o => o.Type == OperationType.Income)
                                .GroupBy(o => new { o.Date.Year, o.Date.Month })
                                .Select(g => g.Sum(o => o.Amount))
                                .DefaultIfEmpty(0)
                                .Average();

        var monthlyExpenses = lastYear.Where(o => o.Type == OperationType.Expense)
                                  .GroupBy(o => new { o.Date.Year, o.Date.Month })
                                  .Select(g => g.Sum(o => o.Amount))
                                  .DefaultIfEmpty(0)
                                  .Average();

        var forecast = new FinancialForecast
        {
            PredictedMonthlyIncome = monthlyIncome,
            PredictedMonthlyExpenses = monthlyExpenses,
            PredictedMonthlySavings = monthlyIncome - monthlyExpenses,
            ForecastMonths = monthsToPredict
        };

        // Добавляем сезонность (простую модель)
        forecast.SeasonalAdjustments = CalculateSeasonalAdjustments(lastYear);

        return forecast;
    }

    /// <summary>
    /// Создание ASCII графиков для консоли.
    /// </summary>
    public string CreateAsciiBarChart(Dictionary<string, decimal> data, int maxWidth = 50)
    {
        if (!data.Any())
            return "Нет данных для отображения";

        var maxValue = data.Values.Max();
        var chart = "";

        foreach (var item in data.OrderByDescending(x => x.Value))
        {
            var barWidth = maxValue > 0 ? (int)((item.Value / maxValue) * maxWidth) : 0;
            var bar = new string('█', barWidth);
            chart += $"{item.Key,-20} | {bar} {item.Value:C}\n";
        }

        return chart;
    }

    private async Task<IEnumerable<Operation>> GetFilteredOperationsAsync(Guid? accountId)
    {
        var operations = await _operationRepository.GetAllAsync();
        return accountId.HasValue ? operations.Where(o => o.BankAccountId == accountId.Value)
                                  : operations;
    }

    private async Task<IEnumerable<BankAccount>> GetFilteredAccountsAsync(Guid? accountId)
    {
        var accounts = await _accountRepository.GetAllAsync();
        return accountId.HasValue ? accounts.Where(a => a.Id == accountId.Value) : accounts;
    }

    // private bool IsLikelyTransfer(Operation op1, Operation op2) {
    //   // Логика определения перевода
    //   return op1.Amount == op2.Amount && op1.Type != op2.Type &&
    //          Math.Abs((op1.Date - op2.Date).TotalHours) < 24 &&
    //          (op1.Description?.Contains("перевод", StringComparison.OrdinalIgnoreCase) == true ||
    //           op2.Description?.Contains("перевод", StringComparison.OrdinalIgnoreCase) == true ||
    //           op1.Description == op2.Description);
    // }

    // private double CalculateTransferConfidence(Operation op1, Operation op2) {
    //   double confidence = 0.5;  // Базовая уверенность

    //  // Увеличиваем уверенность при совпадении описаний
    //  if (op1.Description == op2.Description)
    //    confidence += 0.3;

    //  // Увеличиваем уверенность при близком времени
    //  if (Math.Abs((op1.Date - op2.Date).TotalHours) < 1)
    //    confidence += 0.2;

    //  return Math.Min(confidence, 1.0);
    //}

    private bool IsLikelyTransfer(Operation op1, Operation op2)
    {
        // Основные критерии для определения перевода:
        // 1. Суммы должны быть равными
        // 2. Типы операций должны быть разными (одна расход, другая доход)
        // 3. Время операций должно быть близким (в пределах 24 часов)
        // 4. Дополнительные признаки в описании

        if (op1.Amount != op2.Amount || op1.Type == op2.Type)
            return false;

        // Проверяем временной интервал (в пределах 24 часов)
        var timeDifference = Math.Abs((op1.Date - op2.Date).TotalHours);
        if (timeDifference > 24)
            return false;

        // Проверяем описания на наличие ключевых слов перевода
        var description1 = op1.Description ?? "";
        var description2 = op2.Description ?? "";

        var transferKeywords =
            new[] { "перевод", "transfer", "перевод между счетами", "между счетами" };

        var hasTransferKeyword = transferKeywords.Any(
            keyword => description1.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                       description2.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        // Если есть ключевые слова перевода - считаем переводом
        if (hasTransferKeyword)
            return true;

        // Если описания совпадают (кроме суммы) - тоже считаем переводом
        if (description1.Equals(description2, StringComparison.OrdinalIgnoreCase))
            return true;

        // Дополнительная эвристика: если сумма круглая и временной интервал маленький
        if (timeDifference < 1 && IsRoundAmount(op1.Amount))
            return true;

        return false;
    }

    private bool IsRoundAmount(decimal amount)
    {
        // Считаем сумму "круглой" если она делится на 100, 500, 1000 и т.д.
        return amount % 100 == 0 || amount % 500 == 0 || amount % 1000 == 0;
    }

    private double CalculateTransferConfidence(Operation op1, Operation op2)
    {
        double confidence = 0.5;  // Базовая уверенность

        // Увеличиваем уверенность при совпадении описаний
        var description1 = op1.Description ?? "";
        var description2 = op2.Description ?? "";

        if (description1.Equals(description2, StringComparison.OrdinalIgnoreCase))
            confidence += 0.3;

        // Увеличиваем уверенность при близком времени
        var timeDifference = Math.Abs((op1.Date - op2.Date).TotalHours);
        if (timeDifference < 1)
            confidence += 0.2;

        // Увеличиваем уверенность при наличии ключевых слов перевода
        var transferKeywords = new[] { "перевод", "transfer", "перевод между счетами" };
        var hasTransferKeyword = transferKeywords.Any(
            keyword => description1.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                       description2.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        if (hasTransferKeyword)
            confidence += 0.2;

        // Увеличиваем уверенность для круглых сумм
        if (IsRoundAmount(op1.Amount))
            confidence += 0.1;

        return Math.Min(confidence, 1.0);
    }

    private double CalculateHealthScore(double savingsRate, double emergencyFundMonths)
    {
        var score = 0.0;

        // Оценка на основе норм финансового здоровья
        if (savingsRate >= 0.2)
            score += 40;  // Хорошая норма сбережений
        else if (savingsRate >= 0.1)
            score += 20;
        else if (savingsRate > 0)
            score += 10;

        if (emergencyFundMonths >= 6)
            score += 60;  // Отличный резервный фонд
        else if (emergencyFundMonths >= 3)
            score += 40;
        else if (emergencyFundMonths >= 1)
            score += 20;

        return score;
    }

    private List<string> GenerateRecommendations(double savingsRate, double emergencyFundMonths)
    {
        var recommendations = new List<string>();

        if (savingsRate < 0.1)
            recommendations.Add("💡 Рекомендуется увеличить норму сбережений до 10-20% от доходов");

        if (emergencyFundMonths < 3)
            recommendations.Add("💰 Создайте резервный фонд на 3-6 месяцев расходов");

        if (savingsRate > 0.3 && emergencyFundMonths >= 6)
            recommendations.Add("🎯 Отличные показатели! Рассмотрите инвестиционные возможности");

        return recommendations;
    }

    private Dictionary<string, decimal> CalculateSeasonalAdjustments(
        IEnumerable<Operation> operations)
    {
        // Простая сезонная корректировка по месяцам
        var monthlyAverages =
            operations.GroupBy(o => o.Date.Month)
                .ToDictionary(g => g.Key, g => new MonthlyAverage
                {
                    Income = g.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount),
                    Expenses = g.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount)
                });

        var adjustments = new Dictionary<string, decimal>();

        foreach (var month in monthlyAverages)
        {
            adjustments[$"Месяц {month.Key} доход"] = month.Value.Income;
            adjustments[$"Месяц {month.Key} расход"] = month.Value.Expenses;
        }

        return adjustments;
    }

    private class MonthlyAverage
    {
        public decimal Income { get; set; }
        public decimal Expenses { get; set; }
    }
}

// Классы для отчетов
public class FinancialHealthReport
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetWorth { get; set; }
    public double SavingsRate { get; set; }
    public double EmergencyFundMonths { get; set; }
    public double FinancialHealthScore { get; set; }
    public List<string> Recommendations { get; set; } = new();
}

public class DetectedTransfer
{
    public Operation WithdrawalOperation { get; set; } = null!;
    public Operation DepositOperation { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransferDate { get; set; }
    public double Confidence { get; set; }
}

public class CategoryAnalysisReport
{
    public DateRange Period { get; set; } = null!;
    public List<CategoryStatistic> CategoryStatistics { get; set; } = new();
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
}

public class CategoryStatistic
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int OperationCount { get; set; }
    public decimal AverageAmount { get; set; }
    public OperationType Type { get; set; }
    public double Percentage { get; set; }
}

public class FinancialForecast
{
    public decimal PredictedMonthlyIncome { get; set; }
    public decimal PredictedMonthlyExpenses { get; set; }
    public decimal PredictedMonthlySavings { get; set; }
    public int ForecastMonths { get; set; }
    public Dictionary<string, decimal> SeasonalAdjustments { get; set; } = new();
}

public class DateRange
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public DateRange(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }
}
