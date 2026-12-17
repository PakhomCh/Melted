using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Melted.MeltedCode.Cards
{
    public interface IChoosable
    {
        Task OnChosen(PlayerChoiceContext choiceContext);
    }
}