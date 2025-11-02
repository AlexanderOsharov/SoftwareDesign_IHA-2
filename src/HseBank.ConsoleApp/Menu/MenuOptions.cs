namespace HseBank.ConsoleApp.Menu;

public static class MenuOptions
{
    // Main menu
    public const string ACCOUNT_MANAGEMENT = "1";
    public const string CATEGORY_MANAGEMENT = "2";
    public const string OPERATION_MANAGEMENT = "3";
    public const string ANALYTICS = "4";
    public const string IMPORT_EXPORT = "5";
    public const string EXIT = "6";

    // Account submenu
    public const string CREATE_ACCOUNT = "1";
    public const string LIST_ACCOUNTS = "2";
    public const string UPDATE_ACCOUNT = "3";
    public const string DELETE_ACCOUNT = "4";
    public const string BACK_TO_MAIN = "5";

    // Category submenu
    public const string CREATE_CATEGORY = "1";
    public const string LIST_CATEGORIES = "2";
    public const string UPDATE_CATEGORY = "3";
    public const string DELETE_CATEGORY = "4";
    public const string BACK_TO_MAIN_FROM_CATEGORY = "5";

    // Operation submenu
    public const string CREATE_OPERATION = "1";
    public const string LIST_OPERATIONS = "2";
    public const string DELETE_OPERATION = "3";
    public const string TRANSFER_BETWEEN_ACCOUNTS = "4";
    public const string BACK_TO_MAIN_FROM_OPERATION = "5";

    // Analytics submenu
    public const string BALANCE_DIFFERENCE = "1";
    public const string INCOME_BY_CATEGORY = "2";
    public const string EXPENSES_BY_CATEGORY = "3";
    public const string RECALCULATE_BALANCES = "4";
    public const string ADVANCED_ANALYTICS = "5";
    public const string FINANCIAL_HEALTH = "6";
    public const string DETECT_TRANSFERS = "7";
    public const string FINANCIAL_FORECAST = "8";
    public const string BACK_TO_MAIN_FROM_ANALYTICS = "9";

    // Import/Export submenu
    public const string EXPORT_DATA = "1";
    public const string IMPORT_DATA = "2";
    public const string BACK_TO_MAIN_FROM_IMPORT_EXPORT = "3";
}
