using MaterialDesignThemes.Wpf;
using Microsoft.Xaml.Behaviors;
using rvtPurgeFamilyDocument.ViewModels;
using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace rvtPurgeFamilyDocument.Views.Behaviors
{
    public class TreeViewSelectedItemsBehavior : Behavior<TreeListView>
    {

        public static readonly DependencyProperty SelectedItemsProperty =
            DependencyProperty.Register(
                nameof(SelectedItems),
                typeof(IList),
                typeof(TreeViewSelectedItemsBehavior),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedItemsChanged));

        public IList SelectedItems
        {
            get => (IList)GetValue(SelectedItemsProperty);
            set => SetValue(SelectedItemsProperty, value);
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.SelectionChanged += OnSelectionChanged;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.SelectionChanged -= OnSelectionChanged;
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedItems = AssociatedObject.SelectedItems;
        }

        private static void OnSelectedItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TreeViewSelectedItemsBehavior behavior = (TreeViewSelectedItemsBehavior)d;
            TreeListView treeView = behavior.AssociatedObject;

            if (treeView == null)
                return;

            IList newSelectedItems = e.NewValue as IList;

            if (newSelectedItems != null)
            {
                treeView.SelectedItems.Clear();

                foreach (var item in newSelectedItems)
                {
                    if (treeView.Items.Contains(item))
                    {
                        treeView.SelectedItems.Add(item);
                    }
                }
            }
        }
    }
}
