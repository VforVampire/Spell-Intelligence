namespace SpellIntelligence;

internal interface IDefenseList<T>
{
    int? Count { get; }
    T At(int index);
}

internal struct DefenseScan
{
    internal int? Size;
    internal int Visited;
}

internal static class DefenseSelection
{
    internal const int OwnerCap = 8;
    internal const int StatCap = 128;

    internal static DefenseReason Unique<T, TList>(ref TList list, ref DefenseScan scan, out T? result)
        where T : class where TList : struct, IDefenseList<T?>
    {
        result = null;
        scan.Size = list.Count;
        if (scan.Size is not int size || size < 0)
            return DefenseReason.RegistryUnavailable;
        if (size > OwnerCap)
            return DefenseReason.RegistryCap;
        T? selected = null;
        int matches = 0;
        for (int index = 0; index < size; index++)
        {
            if (list.Count != size)
                return DefenseReason.RegistryChanged;
            scan.Visited++;
            if (list.At(index) is T candidate)
            {
                selected = candidate;
                matches++;
            }
        }
        if (list.Count != size)
            return DefenseReason.RegistryChanged;
        if (matches != 1)
            return matches == 0 ? DefenseReason.OwnerMissing : DefenseReason.OwnerAmbiguous;
        result = selected;
        return DefenseReason.None;
    }

    internal static DefenseStatGate Presence<TList>(ref TList list, ref DefenseScan scan, out int armor, out int dodge)
        where TList : struct, IDefenseList<DefenseStatKind>
    {
        armor = dodge = 0;
        scan.Size = list.Count;
        if (scan.Size is not int size || size < 0)
            return DefenseStatGate.ListUnavailable;
        if (size > StatCap)
            return DefenseStatGate.Cap;
        for (int index = 0; index < size; index++)
        {
            if (list.Count != size)
                return DefenseStatGate.Changed;
            scan.Visited++;
            switch (list.At(index))
            {
                case DefenseStatKind.Armor: armor++; break;
                case DefenseStatKind.Dodge: dodge++; break;
            }
        }
        return list.Count == size ? DefenseStatGate.Complete : DefenseStatGate.Changed;
    }
}
