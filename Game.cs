using System.Collections.Generic;

namespace Tjugoett.Models;

public class Game
{
    private readonly ConsoleUi ui;
    private readonly List<Player> players;
    private readonly Deck deck;
    private readonly Dealer dealer;
    private readonly GameStorage storage;

    public Game()
    {
        Random random = new Random();

        ui = new ConsoleUi();
        players = new List<Player>();
        deck = new Deck(random);
        dealer = new Dealer();
        storage = new GameStorage();
    }

    public void Start()
    {
        ui.ShowWelcome();

        List<Player> savedPlayers = storage.LoadPlayers();

        int choice = ui.AskStartOption(savedPlayers.Count > 0);

        if (choice == 3)
        {
            ui.ShowGoodbye();
            return;
        }

        if (choice == 1)
        {
            players.AddRange(savedPlayers);

            ui.ShowSavedPlayers(players);
        }
        else if (choice == 2)
        {
            ui.ShowNewGameMessage();

            SetupPlayers();
        }

        Round round = new Round(deck, dealer, ui);

        bool playing = true;

        while (playing)
        {
            round.Play(players);

            storage.SavePlayers(players);

            playing = ui.AskPlayAgain();
        }

        ui.ShowGoodbye();
    }
    private void SetupPlayers()
    {
        int numberOfPlayers = ui.AskNumberOfPlayers();

        for (int i = 1; i <= numberOfPlayers; i++)
        {
            string name = ui.AskPlayerName(i);

            players.Add(new Player(name));
        }
    }
}
