using GameCont.Models;
using GameCont.Plugins;

namespace GameCont.Plugin.Example;

public class ExampleScanner : IGameScanner
{
    public string Platform => "Example Store";

    // ストアが入っていないときは空のリストを返し、一覧を読めないときは例外を出す
    public IReadOnlyList<Game> Scan() => [];
}
