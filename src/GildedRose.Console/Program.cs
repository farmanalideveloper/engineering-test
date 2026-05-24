using System.Collections.Generic;

namespace GildedRose.Console;

public class Program
{
    public IList<Item> Items = new List<Item>();

    static void Main(string[] args)
    {
        System.Console.WriteLine("OMGHAI!");

        var app = new Program()
                      {
                          Items = new List<Item>
                                      {
                                          new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
                                          new Item {Name = "Aged Brie", SellIn = 2, Quality = 0},
                                          new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
                                          new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
                                          new Item
                                              {
                                                  Name = "Backstage passes to a TAFKAL80ETC concert",
                                                  SellIn = 15,
                                                  Quality = 20
                                              },
                                          new Item {Name = "Conjured Mana Cake", SellIn = 3, Quality = 6}
                                      }

                      };

        app.UpdateQuality();

        System.Console.ReadKey();
    }

    /// <summary>
    /// Updates <see cref="Items"/> for a single day according to the Gilded Rose kata rules.
    /// </summary>
    /// <remarks>
    /// Rules enforced here:
    /// - Normal items: quality decreases by 1 per day; after sell-by, decreases by 2 per day.
    /// - "Aged Brie": quality increases by 1 per day; after sell-by, increases by 2 per day.
    /// - "Backstage passes": quality increases as the concert approaches; after the concert, quality becomes 0.
    /// - "Sulfuras": never changes.
    /// - "Conjured*": degrades twice as fast as normal items.
    /// - Quality is clamped to [0, 50] for all non-legendary items.
    /// </remarks>
    public void UpdateQuality()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            UpdateItem(Items[i]);
        }
    }

    /// <summary>
    /// Applies the rules for a single item for one day.
    /// </summary>
    private static void UpdateItem(Item item)
    {
        if (IsSulfuras(item))
        {
            return;
        }

        if (IsAgedBrie(item))
        {
            IncreaseQuality(item, 1);
            item.SellIn -= 1;
            if (item.SellIn < 0)
            {
                IncreaseQuality(item, 1);
            }

            return;
        }

        if (IsBackstagePass(item))
        {
            IncreaseQuality(item, 1);
            if (item.SellIn < 11)
            {
                IncreaseQuality(item, 1);
            }

            if (item.SellIn < 6)
            {
                IncreaseQuality(item, 1);
            }

            item.SellIn -= 1;
            if (item.SellIn < 0)
            {
                item.Quality = 0;
            }

            return;
        }

        var degrade = IsConjured(item) ? 2 : 1;
        DecreaseQuality(item, degrade);
        item.SellIn -= 1;
        if (item.SellIn < 0)
        {
            DecreaseQuality(item, degrade);
        }
    }

    private static bool IsAgedBrie(Item item) => item.Name == "Aged Brie";

    private static bool IsBackstagePass(Item item) => item.Name == "Backstage passes to a TAFKAL80ETC concert";

    private static bool IsSulfuras(Item item) => item.Name == "Sulfuras, Hand of Ragnaros";

    /// <summary>
    /// "Conjured" items are identified by name prefix (e.g. "Conjured Mana Cake").
    /// </summary>
    private static bool IsConjured(Item item) => (item.Name ?? "").StartsWith("Conjured", System.StringComparison.OrdinalIgnoreCase);

    private static void IncreaseQuality(Item item, int amount)
    {
        item.Quality = System.Math.Min(50, item.Quality + amount);
    }

    private static void DecreaseQuality(Item item, int amount)
    {
        item.Quality = System.Math.Max(0, item.Quality - amount);
    }
}

public class Item
{
    public string Name { get; set; } = "";

    public int SellIn { get; set; }

    public int Quality { get; set; }
}
