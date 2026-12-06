using System;
using System.Collections.Generic;

using Kule_Savunma_Oyunu.Dusman;

namespace Kule_Savunma_Oyunu.Interfaces
{
    public interface ISaldirilabilir 
    {
        void Saldir(List<Dusman.Dusman> dusmanlar);
    }
}
