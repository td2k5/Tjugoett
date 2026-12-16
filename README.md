# Tjugoett – C# Console Game

## Om projektet

Tjugoett är ett kortspel utvecklat i C# som körs i en konsolapplikation. Spelet går ut på att få en hand med ett värde så nära 21 som möjligt utan att överstiga 21.

Spelarna tävlar mot givaren.

## Funktioner

- Stöd för 1–5 spelare.
- En kortlek med 52 kort.
- Kortleken blandas med Fisher–Yates-algoritmen.
- Ess kan räknas som 1 eller 11.
- Klädda kort (knekt, dam och kung) är värda 10 poäng.
- Givaren drar kort vid 16 poäng eller lägre och stannar vid 17 eller högre.
- Naturlig tjugoett ger särskild vinst.
- Statistik över vinster, förluster och oavgjorda rundor.
- Spelarnas statistik sparas i en JSON-fil.
- ASCII-kortgrafik visas i konsolen.

## Spelregler

1. Varje spelare får två kort.
2. Givaren får också två kort, varav ett är dolt under spelarnas turer.
3. Spelarna väljer om de vill ta ett kort eller stanna.
4. Om en spelare får mer än 21 poäng förlorar spelaren rundan.
5. Givaren drar kort tills handen har minst 17 poäng.
6. Den spelare som har högst poäng utan att överstiga 21 vinner.
7. Naturlig tjugoett består av exakt två kort med värdet 21.


## Klassdiagram

```mermaid
classDiagram
    class Program {
        +Main()
    }

    class Game {
        -ConsoleUi ui
        -List~Player~ players
        -Deck deck
        -Dealer dealer
        -GameStorage storage
        +Start()
        -SetupPlayers()
    }

    class Round {
        -Deck deck
        -Dealer dealer
        -ConsoleUi ui
        +Play(players)
        -DetermineOutcome(player, dealer)
    }

    class Participant {
        <<abstract>>
        +string Name
        +Hand Hand
        +ReceiveCard(card)
        +ClearHand()
    }

    class Player {
        +int Wins
        +int Losses
        +int Pushes
    }

    class Dealer {
        +ShouldHit() bool
    }

    class Hand {
        -List~Card~ cards
        +AddCard(card)
        +Clear()
        +GetValue() int
        +IsSoft() bool
        +IsBust() bool
        +IsBlackjack() bool
    }

    class Deck {
        -List~Card~ cards
        -Random random
        +Shuffle()
        +DealCard() Card
        +PrepareNextRound()
    }

    class Card {
        +Suit Suit
        +Rank Rank
        +GetValue() int
    }

    class ConsoleUi {
        -CardRenderer cardRenderer
    }

    class CardRenderer {
        +ShowCard(card)
        +ShowCards(cards)
    }

    class GameStorage {
        +SavePlayers(players)
        +LoadPlayers() List~Player~
    }

    class PlayerSaveData {
        +string Name
        +int Wins
        +int Losses
        +int Pushes
    }

    class Move {
        <<enumeration>>
        Hit
        Stand
    }

    class Outcome {
        <<enumeration>>
        Win
        Lose
        Push
        Blackjack
    }

    class Rank {
        <<enumeration>>
    }

    class Suit {
        <<enumeration>>
        Hearts
        Diamonds
        Clubs
        Spades
    }

    Participant <|-- Player
    Participant <|-- Dealer
    Participant *-- Hand
    Hand o-- Card
    Deck o-- Card
    Card --> Rank
    Card --> Suit
    Game --> ConsoleUi
    Game --> Deck
    Game --> Dealer
    Game --> GameStorage
    Game --> Player
    Game ..> Round
    Round --> Deck
    Round --> Dealer
    Round --> ConsoleUi
    Round --> Player
    Round ..> Move
    Round ..> Outcome
    ConsoleUi --> CardRenderer
    GameStorage ..> PlayerSaveData
```

## Så startar du spelet

1. Klona repository från GitHub.
2. Öppna projektmappen i Visual Studio Code.
3. Öppna terminalen.
4. Kör följande kommando:

```bash
dotnet run
```

## GitHub

[https://github.com/td2k5/Tjugoett](https://github.com/td2k5/Tjugoett)
