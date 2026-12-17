using MTG.Core.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MTG.Engine.Gameplay;

public interface IPlayerInputReader
{
    string? ReadLine(GameContext gc);
}
