using System.Collections.Generic;
using SCIEPort.Features.Blueprints.Core.Blueprints;

namespace SCIEPort.Features.Blueprints.Core.Transactions
{
    /// <summary>Optional engine semantics, kept separate from the offline grid contract.</summary>
    internal interface IConstructionTerrainGateway
    {
        bool SupportsAttachment(int value, BlockFamily family, int face);
        // Append even on failure: callbacks may mutate terrain before throwing.
        bool ApplyWithJournal(CellPos cell, int value, List<BlockUndoRecord> journal, out string error);
        bool ValuesEquivalent(int current, int expected);
    }
}
