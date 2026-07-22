using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Auto_Test.輔助工具
{
public static class ListBoxSorter
{
    public static void SortItemsByNumberPrefix(this ListBox listBox)
    {
        if (listBox == null)
            throw new ArgumentNullException(nameof(listBox));
        var items = listBox.Items.Cast<string>().ToList();
        if (items.Count == 0 || !items.Any(item => item.Contains(":")))
            return;
        var sortedItems = items
            .Select(item =>
            {
                int number = -1;
                string text = item;
                int colonIndex = item.IndexOf(':');
                if (colonIndex > 0 && colonIndex < item.Length - 1)
                {
                    string numberPart = item.Substring(0, colonIndex).Trim();
                    if (int.TryParse(numberPart, out int parsedNumber))
                    {
                        number = parsedNumber;
                        text = item;
                    }
                }
                return new { Number = number, Text = text };
            })
            .OrderBy(item => item.Number)
            .ThenBy(item => item.Text)
            .Select(item => item.Text)
            .ToList();
        var selectedIndex = listBox.SelectedIndex;
        var selectedItems = listBox.SelectedItems.Cast<string>().ToList();
        listBox.BeginUpdate();
        try
        {
            listBox.Items.Clear();
            listBox.Items.AddRange(sortedItems.ToArray());
            foreach (var selected in selectedItems)
            {
                int index = listBox.Items.IndexOf(selected);
                if (index >= 0)
                {
                    listBox.SetSelected(index, true);
                }
            }
            if (selectedIndex >= 0 && selectedItems.Count == 0 && listBox.Items.Count > 0)
            {
                int newIndex = Math.Min(selectedIndex, listBox.Items.Count - 1);
                listBox.SelectedIndex = newIndex;
            }
        }
        finally
        {
            listBox.EndUpdate();
        }
    }

    public static void SortListBoxItemsNumerically(this ListBox listBox)
    {
        var items = listBox.Items.Cast<string>().ToArray();
        Array.Sort(items, new NumericPrefixComparer());
        listBox.BeginUpdate();
        try
        {
            listBox.Items.Clear();
            listBox.Items.AddRange(items);
        }
        finally
        {
            listBox.EndUpdate();
        }
    }
}

public class NumericPrefixComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        int numX = ExtractPrefixNumber(x);
        int numY = ExtractPrefixNumber(y);
        if (numX != numY)
            return numX.CompareTo(numY);
        return string.Compare(x, y, StringComparison.Ordinal);
    }

    private int ExtractPrefixNumber(string s)
    {
        if (string.IsNullOrEmpty(s))
            return -1;
        int endIndex = -1;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == ':' || s[i] == ' ' || s[i] == '.')
            {
                endIndex = i;
                break;
            }
            if (!char.IsDigit(s[i]))
            {
                if (i == 0)
                    return -1;
                endIndex = i;
                break;
            }
        }
        if (endIndex == -1 && char.IsDigit(s[0]))
        {
            return int.TryParse(s, out int num) ? num : -1;
        }
        if (endIndex > 0 && int.TryParse(s.Substring(0, endIndex), out int number))
        {
            return number;
        }
        return -1;
    }
}
}