using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using Blaze.Scripts.Enums;

namespace Blaze.Scripts.Mechanics;

public sealed class CandleState
{
    private readonly List<CardModel> _cards = [];
    public event Action? Changed;

    public IReadOnlyList<CardModel> Cards => _cards;
    public int CandledThisCombat { get; private set; }

    public bool Contains(CardModel card) => _cards.Contains(card);
    public void Add(CardModel card)
    {
        if (_cards.Contains(card))
        {
            CardCmd.ApplyKeyword(card, BlazeKeywords.CandledKeyword);
            return;
        }

        CardCmd.ApplyKeyword(card, BlazeKeywords.CandledKeyword);
        _cards.Add(card);
        CandledThisCombat++;
        Changed?.Invoke();
    }

    public CardModel? GetAt(int index)
    {
        if (index < 0 || index >= _cards.Count)
        {
            return null;
        }

        return _cards[index];
    }

    public CardModel? RemoveAt(int index)
    {
        var card = GetAt(index);
        if (card != null)
        {
            _cards.RemoveAt(index);
            Changed?.Invoke();
        }

        return card;
    }

    public void Clear()
    {
        CandledThisCombat = 0;
        _cards.Clear();
        Changed?.Invoke();
    }
}

