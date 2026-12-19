#nullable enable
using System;

namespace ArmyRanks;

/// <summary>Which service's ranks to show. U.S. Army is the default.</summary>
public enum RankSystem
{
    USArmy,
    BritishArmy,
    USMarineCorps,
}

/// <summary>
/// One rank, e.g. Sergeant / SGT / E-5. PayGrade holds the U.S. pay grade or, for the
/// British Army, the NATO code (OR-6, OF-3). Icon names the emblem PNG in the client's
/// Icons folder; when left out the abbreviation is used.
/// </summary>
public record ArmyRank(string Title, string Abbreviation, string PayGrade, string? Icon = null)
{
    /// <summary>File name (without .png) of this rank's emblem.</summary>
    public string IconKey => Icon ?? Abbreviation;

    /// <summary>"Sergeant (SGT / E-5)"</summary>
    public override string ToString() => $"{Title} ({Abbreviation} / {PayGrade})";
}

/// <summary>
/// Player level (1-79) to a U.S. Army, British Army or U.S. Marine Corps rank. Written as level ranges so it reads like the
/// spec; ForLevel() does the lookup. Both the server mod and the client plugin compile
/// this same file, so the two can never disagree.
/// </summary>
public static class ArmyRankTable
{
    public const int MaxLevel = 79;

    private static readonly (int From, int To, ArmyRank Rank)[] UsRanges =
    [
        // Junior Enlisted
        (1, 1, new("Private", "PV1", "E-1")),
        (2, 2, new("Private", "PV2", "E-2")),
        (3, 3, new("Private First Class", "PFC", "E-3")),

        // Non-Commissioned Officers
        (4, 5, new("Specialist", "SPC", "E-4")),
        (6, 6, new("Corporal", "CPL", "E-4")),
        (7, 9, new("Sergeant", "SGT", "E-5")),
        (10, 12, new("Staff Sergeant", "SSG", "E-6")),
        (13, 15, new("Sergeant First Class", "SFC", "E-7")),

        // Senior NCOs
        (16, 18, new("Master Sergeant", "MSG", "E-8")),
        (19, 21, new("First Sergeant", "1SG", "E-8")),
        (22, 24, new("Sergeant Major", "SGM", "E-9")),
        (25, 25, new("Command Sergeant Major", "CSM", "E-9")),

        // Warrant Officers
        (26, 27, new("Warrant Officer I", "WO1", "W-1")),
        (28, 29, new("Chief Warrant Officer II", "CW2", "W-2")),
        (30, 31, new("Chief Warrant Officer III", "CW3", "W-3")),
        (32, 33, new("Chief Warrant Officer IV", "CW4", "W-4")),
        (34, 35, new("Chief Warrant Officer V", "CW5", "W-5")),

        // Company Grade Officers
        (36, 38, new("Second Lieutenant", "2LT", "O-1")),
        (39, 41, new("First Lieutenant", "1LT", "O-2")),
        (42, 45, new("Captain", "CPT", "O-3")),

        // Field Grade Officers
        (46, 48, new("Major", "MAJ", "O-4")),
        (49, 52, new("Lieutenant Colonel", "LTC", "O-5")),
        (53, 55, new("Colonel", "COL", "O-6")),

        // General Officers
        (56, 60, new("Brigadier General", "BG", "O-7")),
        (61, 65, new("Major General", "MG", "O-8")),
        (66, 70, new("Lieutenant General", "LTG", "O-9")),
        (71, 78, new("General", "GEN", "O-10")),

        // The Ultimate End Game
        (79, 79, new("General of the Army", "GA", "O-11")),
    ];

    private static readonly (int From, int To, ArmyRank Rank)[] BritishRanges =
    [
        // Other Ranks. There is no Private badge, so Private wears the Lance Corporal stripe.
        (1, 1, new("Private", "Pte", "OR-2", "UK_LCpl")),
        (2, 3, new("Lance Corporal", "LCpl", "OR-3", "UK_LCpl")),
        (4, 6, new("Corporal", "Cpl", "OR-4", "UK_Cpl")),
        (7, 10, new("Sergeant", "Sgt", "OR-6", "UK_Sgt")),
        (11, 14, new("Staff Sergeant", "SSgt", "OR-7", "UK_SSgt")),
        (15, 18, new("Colour Sergeant", "CSgt", "OR-7", "UK_SSgt")),

        // Warrant Officers
        (19, 21, new("Company Sergeant Major", "CSM", "OR-8", "UK_CSM")),
        (22, 24, new("Regimental Quartermaster Sergeant", "RQMS", "OR-8", "UK_RQMS")),
        (25, 28, new("Regimental Sergeant Major", "RSM", "OR-9", "UK_RSM")),
        (29, 30, new("Army Sergeant Major", "ASM", "OR-9", "UK_ASM")),

        // Officer Cadet and Junior Officers
        (31, 33, new("Officer Cadet", "OCdt", "OF-D", "UK_OCdt")),
        (34, 37, new("Second Lieutenant", "2Lt", "OF-1", "UK_2Lt")),
        (38, 41, new("Lieutenant", "Lt", "OF-1", "UK_Lt")),
        (42, 45, new("Captain", "Capt", "OF-2", "UK_Capt")),

        // Field Officers
        (46, 49, new("Major", "Maj", "OF-3", "UK_Maj")),
        (50, 53, new("Lieutenant Colonel", "Lt Col", "OF-4", "UK_LtCol")),
        (54, 57, new("Colonel", "Col", "OF-5", "UK_Col")),
        (58, 62, new("Brigadier", "Brig", "OF-6", "UK_Brig")),

        // General Officers
        (63, 67, new("Major General", "Maj Gen", "OF-7", "UK_MajGen")),
        (68, 72, new("Lieutenant General", "Lt Gen", "OF-8", "UK_LtGen")),
        (73, 78, new("General", "Gen", "OF-9", "UK_Gen")),

        // The Ultimate End Game
        (79, 79, new("Field Marshal", "FM", "OF-10", "UK_FM")),
    ];

    private static readonly (int From, int To, ArmyRank Rank)[] MarineRanges =
    [
        // Junior Enlisted. There is no Private insignia, so Private wears the PFC chevron.
        (1, 1, new("Private", "Pvt", "E-1", "USMC_PFC")),
        (2, 2, new("Private First Class", "PFC", "E-2", "USMC_PFC")),
        (3, 3, new("Lance Corporal", "LCpl", "E-3", "USMC_LCpl")),

        // Non-Commissioned Officers
        (4, 6, new("Corporal", "Cpl", "E-4", "USMC_Cpl")),
        (7, 9, new("Sergeant", "Sgt", "E-5", "USMC_Sgt")),

        // Staff NCOs
        (10, 12, new("Staff Sergeant", "SSgt", "E-6", "USMC_SSgt")),
        (13, 15, new("Gunnery Sergeant", "GySgt", "E-7", "USMC_GySgt")),
        (16, 17, new("Master Sergeant", "MSgt", "E-8", "USMC_MSgt")),
        (18, 19, new("First Sergeant", "1stSgt", "E-8", "USMC_1stSgt")),
        (20, 21, new("Master Gunnery Sergeant", "MGySgt", "E-9", "USMC_MGySgt")),
        (22, 24, new("Sergeant Major", "SgtMaj", "E-9", "USMC_SgtMaj")),
        (25, 25, new("Sergeant Major of the Marine Corps", "SMMC", "E-9", "USMC_SMMC")),

        // Warrant Officers
        (26, 27, new("Warrant Officer 1", "WO", "W-1", "USMC_WO")),
        (28, 29, new("Chief Warrant Officer 2", "CWO2", "W-2", "USMC_CWO2")),
        (30, 31, new("Chief Warrant Officer 3", "CWO3", "W-3", "USMC_CWO3")),
        (32, 33, new("Chief Warrant Officer 4", "CWO4", "W-4", "USMC_CWO4")),
        (34, 35, new("Chief Warrant Officer 5", "CWO5", "W-5", "USMC_CWO5")),

        // Company Grade Officers. Bars, eagle and stars are the same in every U.S. service,
        // so those ranks share the Army emblems.
        (36, 38, new("Second Lieutenant", "2ndLt", "O-1", "2LT")),
        (39, 41, new("First Lieutenant", "1stLt", "O-2", "1LT")),
        (42, 45, new("Captain", "Capt", "O-3", "USMC_Capt")),

        // Field Grade Officers
        (46, 48, new("Major", "Maj", "O-4", "USMC_Maj")),
        (49, 52, new("Lieutenant Colonel", "LtCol", "O-5", "USMC_LtCol")),
        (53, 55, new("Colonel", "Col", "O-6", "COL")),

        // General Officers. The Marine Corps has no five-star rank, so General is the top.
        (56, 60, new("Brigadier General", "BGen", "O-7", "BG")),
        (61, 65, new("Major General", "MajGen", "O-8", "MG")),
        (66, 70, new("Lieutenant General", "LtGen", "O-9", "LTG")),
        (71, 79, new("General", "Gen", "O-10", "GEN")),
    ];

    private static (int From, int To, ArmyRank Rank)[] RangesFor(RankSystem system) => system switch
    {
        RankSystem.BritishArmy => BritishRanges,
        RankSystem.USMarineCorps => MarineRanges,
        _ => UsRanges,
    };

    /// <summary>
    /// Where a level sits inside its rank's level range, from 1. Returns 0 when the rank
    /// covers a single level, so it needs no grade (Corporal, General of the Army).
    /// </summary>
    public static int GradeForLevel(int level, RankSystem system = RankSystem.USArmy)
    {
        var ranges = RangesFor(system);
        var clamped = level < 1 ? 1 : level > MaxLevel ? MaxLevel : level;
        foreach (var (from, to, _) in ranges)
        {
            if (clamped >= from && clamped <= to)
            {
                return from == to ? 0 : clamped - from + 1;
            }
        }

        return 0;
    }

    /// <summary>1 to I, 4 to IV, 8 to VIII. Empty for 0.</summary>
    public static string ToRoman(int number)
    {
        var result = "";
        foreach (var (value, numeral) in new[] { (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I") })
        {
            while (number >= value)
            {
                result += numeral;
                number -= value;
            }
        }

        return result;
    }

    /// <summary>Rank for a player level. Below 1 counts as 1; above 79 stays the top rank.</summary>
    public static ArmyRank ForLevel(int level, RankSystem system = RankSystem.USArmy)
    {
        var ranges = RangesFor(system);
        // Manual clamp: Math.Clamp doesn't exist in the .NET Framework the game client uses.
        var clamped = level < 1 ? 1 : level > MaxLevel ? MaxLevel : level;
        foreach (var (from, to, rank) in ranges)
        {
            if (clamped >= from && clamped <= to)
            {
                return rank;
            }
        }

        throw new InvalidOperationException($"No rank defined for level {clamped}");
    }
}
