using GameLibraryManager.Enums;
using GameLibraryManager.Exporters;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Strategies.Search;
using GameLibraryManager.Strategies.Sort;

namespace GameLibraryManager.Factories;
/// <summary>
/// this factory maps enum picks to real classes so menus don't have to care how they're built
/// </summary>
public static class StrategyFactory
{
    ///<summary> creates the selected sorting strategy </summary>
    public static IPlayerSortStrategy CreateSortStrategy(SortMode mode)
    {
        return mode switch
        {
            SortMode.ManualInsertionHighScore => new ManualInsertionSortStrategy(),
            SortMode.ManualBubbleHours => new ManualBubbleSortStrategy(),
            SortMode.BuiltInHighScore => new BuiltInSortStrategy(),
            //blow up loudly if a new sort mode wasn't wired up here
            _ => throw new ArgumentOutOfRangeException(nameof(mode), "Unsupported sort mode.")
        };
    }

    // picks the search algorithm so callers only ask for linear or binary
    public static IPlayerSearchStrategy CreateSearchStrategy(SearchMode mode)
    {
        return mode switch
        {
            SearchMode.LinearIdOrUsername => new LinearPlayerSearchStrategy(),
            SearchMode.BinaryById => new BinaryPlayerSearchStrategy(),
            //don't guess a fallback search if someone passes a bogus mode
            _ => throw new ArgumentOutOfRangeException(nameof(mode), "Unsupported search mode.")
        };
    }

    // Creates the selected report exporter
    public static IReportExporter CreateReportExporter(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.Txt => new TxtReportExporter(),
            ExportFormat.Csv => new CsvReportExporter(),
            //Stops unknown formats from silently writing the wrong file type
            _ => throw new ArgumentOutOfRangeException(nameof(format), "Unsupported export format.")
        };
    }
}