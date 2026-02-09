using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ConsoleTables;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GitSandbox;

internal static class Program
{
    private static readonly MyDbContext Context;
    private static readonly IReadOnlyList<DbSetOption> TableList;

    static Program()
    {
        var services = new ServiceCollection();
        services.AddDbContext<MyDbContext>(o => o.UseInMemoryDatabase("MyDb"));
        var sp = services.BuildServiceProvider();
        Context = sp.GetRequiredService<MyDbContext>();
        Context.Database.EnsureCreated();

        // Build table list once
        var tables = new List<DbSetOption>();
        foreach (var et in Context.Model.GetEntityTypes())
        {
            var tableName = et.GetTableName();
            if (!string.IsNullOrWhiteSpace(tableName))
            {
                tables.Add(new DbSetOption(et));
            }
        }

        TableList = tables.OrderBy(t => t.Name).ToList();
    }

    public static void Main(string[] args)
    {
        int index = 0;
        Console.CursorVisible = false;

        while (true)
        {
            while (true)
            {
                RenderMenu(index);
                var key = Console.ReadKey(intercept: true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        index = index == 0 ? TableList.Count - 1 : index - 1;
                        RenderMenu(index);
                        break;

                    case ConsoleKey.DownArrow:
                        index = index == TableList.Count - 1 ? 0 : index + 1;
                        RenderMenu(index);
                        break;

                    case ConsoleKey.Enter:
                        var selection = TableList[index];
                        RenderTable(selection);
                        var exitTable = WaitForEnterOrExit();
                        if (exitTable == ExitChoice.Exit)
                        {
                            ExitWithStickyFooter();
                            return;
                        }
                        RenderMenu(index);
                        break;

                    case ConsoleKey.Q:
                        ExitWithStickyFooter();
                        return;
                }
            }
        }
    }

    // Renders the menu at top-left, no tailing lines, no screen growth
    private static void RenderMenu(int selectedIndex)
    {
        ResetToTop();
        WriteLine("Use up/down arrow keys and press ENTER to select (Q to quit):");

        for (int i = 0; i < TableList.Count; i++)
        {
            var name = TableList[i].Name;
            if (i == selectedIndex)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                WriteLine($"> {name} <");
                Console.ResetColor();
            }
            else
            {
                WriteLine($"  {name}");
            }
        }

        // Keep cursor right after the menu (no extra lines emitted)
        PlaceCursorAfterCurrentView();
        MoveToTop();
    }

    // Renders the selected table, replacing the menu
    private static void RenderTable(DbSetOption option)
    {
        ResetToTop();

        WriteLine($"TABLE: {option.Name}");
        WriteLine();

        if (option.Columns.Length == 0)
        {
            WriteLine("No columns to display.");
        }
        else
        {
            var table = BuildConsoleTable(option);
            table.Write(Format.Minimal);
        }

        WriteLine();
        WriteLine("Press ENTER to return to the main menu, or Q to close the application.");

        PlaceCursorAfterCurrentView();
        MoveToTop();
    }

    private static void MoveToTop()
    {
        try
        {
#pragma warning disable CA1416
            Console.SetWindowPosition(0, 0);
#pragma warning restore CA1416
        }
        catch
        {
            // ignore if not supported
        }
    }

    private static ConsoleTable BuildConsoleTable(DbSetOption option)
    {
        var headers = option.Columns.Select(p => p.Name).ToArray();
        var table = new ConsoleTable(headers);

        var dbSet = option.GetDbSet(Context);
        // Order by first PK for stable output
        if (option.PrimaryKey?.Properties.Count > 0)
        {
            var param = System.Linq.Expressions.Expression.Parameter(option.EntityType.ClrType, "e");
            var keyProp = option.PrimaryKey.Properties[0];
            var propExpr = System.Linq.Expressions.Expression.Property(param, keyProp.PropertyInfo!);
            var lambdaType = typeof(Func<,>).MakeGenericType(option.EntityType.ClrType, propExpr.Type);
            var lambda = System.Linq.Expressions.Expression.Lambda(lambdaType, propExpr, param);
            var orderByMethod = typeof(Queryable).GetMethods()
                .First(m => m.Name == nameof(Queryable.OrderBy) && m.GetParameters().Length == 2)
                .MakeGenericMethod(option.EntityType.ClrType, propExpr.Type);
            dbSet = (IQueryable)orderByMethod.Invoke(null, [dbSet, lambda])!;
        }

        foreach (var entity in dbSet)
        {
            object?[] values = new object?[option.Columns.Length];
            for (int i = 0; i < option.Columns.Length; i++)
            {
                var p = option.Columns[i];
                object? val = p.IsShadowProperty()
                    ? Context.Entry(entity).Property(p.Name).CurrentValue
                    : p.GetGetter().GetClrValue(entity);
                values[i] = val ?? "NULL";
            }
            table.AddRow(values);
        }

        return table;
    }

    private enum ExitChoice { Back, Exit }

    private static ExitChoice WaitForEnterOrExit()
    {
        while (true)
        {
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    return ExitChoice.Back;
                case ConsoleKey.Q:
                    return ExitChoice.Exit;
            }
        }
    }

    private static void ResetToTop()
    {
        Console.Clear();
        Console.WriteLine("\x1b[3J");
        Console.SetCursorPosition(0, 0);
    }

    // Writes a single line without leaving trailing junk
    private static void WriteLine(string? text = null)
    {
        text ??= string.Empty;
        var width = Math.Max(1, Console.BufferWidth);
        if (text.Length >= width)
        {
            Console.WriteLine(text);
        }
        else
        {
            Console.Write(text);
            Console.WriteLine(new string(' ', width - text.Length));
        }
    }

    private static void PlaceCursorAfterCurrentView()
    {
        Console.SetCursorPosition(0, Console.CursorTop);
    }

    private static void ExitWithStickyFooter()
    {
        Console.CursorVisible = true;

        if (Console.CursorLeft != 0)
            Console.WriteLine();

        Console.WriteLine("Exiting application.");

        try
        {
            int lastLine = Console.CursorTop - 1;
            int targetTop = Math.Max(0, lastLine - (Console.WindowHeight - 1));
            targetTop = Math.Min(targetTop, Math.Max(0, Console.BufferHeight - Console.WindowHeight));
#pragma warning disable CA1416
            Console.SetWindowPosition(Console.WindowLeft, targetTop);
#pragma warning restore CA1416
        }
        catch
        {
             // ignore if not supported
        }
    }

    private sealed class DbSetOption
    {
        private readonly MethodInfo _genericSet;
        public string Name { get; }
        public IEntityType EntityType { get; }
        public IProperty[] Columns { get; }
        public IKey? PrimaryKey { get; }

        public DbSetOption(IEntityType entityType)
        {
            Name = entityType.GetTableName()!;
            EntityType = entityType;

            var allProps = entityType.GetProperties().ToArray();
            var navigationNames = entityType.GetNavigations().Select(n => n.Name).ToHashSet();
            Columns = allProps.Where(p => !navigationNames.Contains(p.Name)).ToArray();

            _genericSet = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
                                            .MakeGenericMethod(entityType.ClrType);
            PrimaryKey = entityType.FindPrimaryKey();
        }

        public IQueryable GetDbSet(MyDbContext dbContext, bool noTracking = true)
        {
            var dbSet = (IQueryable)_genericSet.Invoke(dbContext, null)!;
            if (!noTracking) return dbSet;

            var asNoTracking = typeof(EntityFrameworkQueryableExtensions)
                .GetMethods()
                .First(m => m is
                            {
                                Name: nameof(EntityFrameworkQueryableExtensions.AsNoTracking),
                                IsGenericMethodDefinition: true
                            }
                            && m.GetParameters().Length == 1)
                .MakeGenericMethod(EntityType.ClrType);

            return (IQueryable)asNoTracking.Invoke(null, [dbSet])!;
        }
    }
}