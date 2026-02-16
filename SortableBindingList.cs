using System.ComponentModel;
using System.Reflection;

namespace notePort;

public class SortableBindingList<T> : BindingList<T>
{
    private PropertyDescriptor? _propertyDescriptor;
    private ListSortDirection _listSortDirection;

    public SortableBindingList()
    {
    }

    public SortableBindingList(IEnumerable<T> collection)
    {
        foreach (var item in collection)
        {
            Add(item);
        }
    }

    protected override bool IsSortedCore => _propertyDescriptor != null;
    protected override bool SupportsSortingCore => true;
    protected override ListSortDirection SortDirectionCore => _listSortDirection;
    protected override PropertyDescriptor? SortPropertyCore => _propertyDescriptor;

    protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
    {
        _propertyDescriptor = property;
        _listSortDirection = direction;

        var list = Items as List<T>;
        if (list == null) return;

        var comparer = new PropertyComparer<T>(property, direction);
        list.Sort(comparer);

        OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
    }

    protected override void RemoveSortCore()
    {
        _propertyDescriptor = null;
        OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
    }

    private class PropertyComparer<U> : IComparer<U>
    {
        private readonly PropertyDescriptor _property;
        private readonly ListSortDirection _direction;

        public PropertyComparer(PropertyDescriptor property, ListSortDirection direction)
        {
            _property = property;
            _direction = direction;
        }

        public int Compare(U? x, U? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            var valueX = _property.GetValue(x);
            var valueY = _property.GetValue(y);

            if (valueX == null && valueY == null) return 0;
            if (valueX == null) return -1;
            if (valueY == null) return 1;

            int result;

            if (valueX is IComparable comparable)
            {
                result = comparable.CompareTo(valueY);
            }
            else
            {
                result = string.Compare(valueX.ToString(), valueY.ToString(), StringComparison.Ordinal);
            }

            return _direction == ListSortDirection.Ascending ? result : -result;
        }
    }
}
