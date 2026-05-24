using Xunit;

using App = global::GildedRose.Console.Program;
using InventoryItem = global::GildedRose.Console.Item;

namespace GildedRose.Tests;

public class GildedRoseKataTests
{
    [Fact]
    public void Normal_item_decreases_quality_and_sellin_by_1()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20 } }
        };

        app.UpdateQuality();

        Assert.Equal(9, app.Items[0].SellIn);
        Assert.Equal(19, app.Items[0].Quality);
    }

    [Fact]
    public void Normal_item_degrades_twice_as_fast_after_sellby()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Elixir of the Mongoose", SellIn = 0, Quality = 7 } }
        };

        app.UpdateQuality();

        Assert.Equal(-1, app.Items[0].SellIn);
        Assert.Equal(5, app.Items[0].Quality);
    }

    [Fact]
    public void Quality_is_never_negative()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 0 } }
        };

        app.UpdateQuality();

        Assert.Equal(4, app.Items[0].SellIn);
        Assert.Equal(0, app.Items[0].Quality);
    }

    [Fact]
    public void Aged_brie_increases_in_quality()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Aged Brie", SellIn = 2, Quality = 0 } }
        };

        app.UpdateQuality();

        Assert.Equal(1, app.Items[0].SellIn);
        Assert.Equal(1, app.Items[0].Quality);
    }

    [Fact]
    public void Aged_brie_increases_twice_as_fast_after_sellby()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Aged Brie", SellIn = 0, Quality = 0 } }
        };

        app.UpdateQuality();

        Assert.Equal(-1, app.Items[0].SellIn);
        Assert.Equal(2, app.Items[0].Quality);
    }

    [Fact]
    public void Quality_is_never_more_than_50_for_non_sulfuras()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Aged Brie", SellIn = 2, Quality = 50 } }
        };

        app.UpdateQuality();

        Assert.Equal(1, app.Items[0].SellIn);
        Assert.Equal(50, app.Items[0].Quality);
    }

    [Fact]
    public void Sulfuras_never_changes()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 } }
        };

        app.UpdateQuality();

        Assert.Equal(0, app.Items[0].SellIn);
        Assert.Equal(80, app.Items[0].Quality);
    }

    [Theory]
    [InlineData(15, 20, 14, 21)] // > 10 days
    [InlineData(10, 20, 9, 22)]  // 10 days or less
    [InlineData(5, 20, 4, 23)]   // 5 days or less
    public void Backstage_passes_increase_as_concert_approaches(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var app = new App
        {
            Items = new[]
            {
                new InventoryItem
                {
                    Name = "Backstage passes to a TAFKAL80ETC concert",
                    SellIn = sellIn,
                    Quality = quality
                }
            }
        };

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, app.Items[0].SellIn);
        Assert.Equal(expectedQuality, app.Items[0].Quality);
    }

    [Fact]
    public void Backstage_passes_drop_to_zero_after_concert()
    {
        var app = new App
        {
            Items = new[]
            {
                new InventoryItem
                {
                    Name = "Backstage passes to a TAFKAL80ETC concert",
                    SellIn = 0,
                    Quality = 20
                }
            }
        };

        app.UpdateQuality();

        Assert.Equal(-1, app.Items[0].SellIn);
        Assert.Equal(0, app.Items[0].Quality);
    }

    [Fact]
    public void Conjured_items_degrade_twice_as_fast_as_normal_items()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Conjured Mana Cake", SellIn = 3, Quality = 6 } }
        };

        app.UpdateQuality();

        Assert.Equal(2, app.Items[0].SellIn);
        Assert.Equal(4, app.Items[0].Quality);
    }

    [Fact]
    public void Conjured_items_degrade_four_per_day_after_sellby()
    {
        var app = new App
        {
            Items = new[] { new InventoryItem { Name = "Conjured Mana Cake", SellIn = 0, Quality = 6 } }
        };

        app.UpdateQuality();

        Assert.Equal(-1, app.Items[0].SellIn);
        Assert.Equal(2, app.Items[0].Quality);
    }
}
