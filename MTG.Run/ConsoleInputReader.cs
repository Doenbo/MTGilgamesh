using MTG.Core.Helper;
using MTG.Engine.Gameplay;
using System;
using System.Collections.Generic;
using System.Text;

namespace MTG.Run;

public class ConsoleInputReader : IPlayerInputReader
{
    private readonly List<string> _commandHistory = [];
    private int _historyIndex = -1;

    public async Task<string?> ReadLineAsync(GameContext context)
    {
        return "";//await Task.Run(() => ReadLine(context));
    }

    public string? ReadLine(GameContext context)
    {
        Console.Write("> ");
        var inputBuffer = new StringBuilder();
        _historyIndex = _commandHistory.Count;

        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                var result = inputBuffer.ToString().Trim().ToUpperInvariant();

                if (!string.IsNullOrEmpty(result))
                {
                    if (_commandHistory.Count == 0 || _commandHistory[^1] != result)
                    {
                        _commandHistory.Add(result);
                    }
                }

                if (TryHandleGlobalCommand(context, result))
                {
                    inputBuffer.Clear();
                    Console.Write("> ");
                    _historyIndex = _commandHistory.Count;
                    continue;
                }

                return result;
            }
            else if (keyInfo.Key == ConsoleKey.Backspace)
            {
                if (inputBuffer.Length > 0)
                {
                    inputBuffer.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (keyInfo.Key == ConsoleKey.UpArrow)
            {
                if (_commandHistory.Count > 0 && _historyIndex > 0)
                {
                    _historyIndex--;
                    ClearCurrentLine(inputBuffer.Length);
                    inputBuffer.Clear();
                    inputBuffer.Append(_commandHistory[_historyIndex]);
                    Console.Write(inputBuffer.ToString());
                }
            }
            else if (keyInfo.Key == ConsoleKey.DownArrow)
            {
                if (_commandHistory.Count > 0 && _historyIndex < _commandHistory.Count - 1)
                {
                    _historyIndex++;
                    ClearCurrentLine(inputBuffer.Length);
                    inputBuffer.Clear();
                    inputBuffer.Append(_commandHistory[_historyIndex]);
                    Console.Write(inputBuffer.ToString());
                }
                else if (_historyIndex >= _commandHistory.Count - 1)
                {
                    _historyIndex = _commandHistory.Count;
                    ClearCurrentLine(inputBuffer.Length);
                    inputBuffer.Clear();
                }
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                inputBuffer.Append(keyInfo.KeyChar);
                Console.Write(keyInfo.KeyChar);
            }
        }
    }

    private bool TryHandleGlobalCommand(GameContext context, string command)
    {
        switch (command)
        {
            case "B":
                context.Display.RenderBattlefield(context);
                return true;

            case "M":
                context.Display.RenderManaPool(context);
                return true;

            case "S":
                context.Display.RenderStack(context);
                return true;

            default:
                return false;
        }
    }

    private void ClearCurrentLine(int currentLength)
    {
        Console.Write(new string('\b', currentLength));
        Console.Write(new string(' ', currentLength));
        Console.Write(new string('\b', currentLength));
        Console.Write("> ");
    }
}
