using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitProjectFamilyRenamer_R24.UI
{
    public partial class RenamerWindow : Window
    {
        private Document _doc;
        private System.Windows.Threading.DispatcherTimer _searchTimer;
        public ObservableCollection<FamilyItemModel> Families { get; set; } = new ObservableCollection<FamilyItemModel>();


        public int UpdateTrigger
        {
            get { return (int)GetValue(UpdateTriggerProperty); }
            set { SetValue(UpdateTriggerProperty, value); }
        }

        public static readonly DependencyProperty UpdateTriggerProperty =
            DependencyProperty.Register("UpdateTrigger", typeof(int), typeof(RenamerWindow), new PropertyMetadata(0));

        public RenamerWindow(Document doc)
        {
            InitializeComponent();
            _doc = doc;
            dataGridFamilies.ItemsSource = Families;

            // Setup Grouping
            var cvs = System.Windows.Data.CollectionViewSource.GetDefaultView(Families);
            cvs.GroupDescriptions.Add(new System.Windows.Data.PropertyGroupDescription("CategoryName"));

            // Setup Search Timer (Debounce)
            _searchTimer = new System.Windows.Threading.DispatcherTimer();
            _searchTimer.Interval = TimeSpan.FromSeconds(1);
            _searchTimer.Tick += SearchTimer_Tick;

            // Subscribe to selection change to trigger UI update
            FamilyItemModel.SelectionChanged += (s, e) => { UpdateTrigger++; };

            LoadFamilies();
        }

        private void LoadFamilies()
        {
            Families.Clear();
            
            // Get all families loaded in the document that are editable
            FilteredElementCollector collector = new FilteredElementCollector(_doc);
            collector.OfClass(typeof(Family));

            var familyList = collector.Cast<Family>().Where(f => f.IsEditable).OrderBy(f => f.Name).ToList();

            foreach (var fam in familyList)
            {
                Families.Add(new FamilyItemModel
                {
                    RevitFamily = fam,
                    OriginalName = fam.Name,
                    NewName = fam.Name,
                    CategoryName = fam.FamilyCategory?.Name ?? "Uncategorized"
                });
            }

            txtStatusCount.Text = $"{Families.Count} families loaded";
        }

        private void BtnApplyPreview_Click(object sender, RoutedEventArgs e)
        {
            string findText = txtFind.Text;
            string replaceText = txtReplace.Text;

            if (string.IsNullOrEmpty(findText)) return;

            foreach (var fam in Families)
            {
                if (fam.IsSelected)
                {
                    fam.NewName = fam.OriginalName.Replace(findText, replaceText);
                    fam.Status = "Pending";
                }
            }
        }

        private void BtnExecute_Click(object sender, RoutedEventArgs e)
        {
            var familiesToRename = Families.Where(f => f.IsSelected && f.OriginalName != f.NewName).ToList();

            if (familiesToRename.Count == 0)
            {
                MessageBox.Show("No families selected or no names changed.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to rename {familiesToRename.Count} families in the project?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            int successCount = 0;

            using (Transaction t = new Transaction(_doc, "Rename Families"))
            {
                t.Start();

                foreach (var fam in familiesToRename)
                {
                    try
                    {
                        fam.RevitFamily.Name = fam.NewName;
                        fam.OriginalName = fam.NewName;
                        fam.Status = "Success";
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        fam.Status = "Error: " + ex.Message;
                    }
                }

                t.Commit();
            }

            MessageBox.Show($"Successfully renamed {successCount} families.", "Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void TxtLiveFilter_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _searchTimer?.Stop();
            _searchTimer?.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer?.Stop();

            if (dataGridFamilies.ItemsSource == null) return;
            System.ComponentModel.ICollectionView view = System.Windows.Data.CollectionViewSource.GetDefaultView(dataGridFamilies.ItemsSource);
            if (view == null) return;

            string searchText = txtLiveFilter.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                view.Filter = null;
                view.Refresh();
            }
            else
            {
                try
                {
                    // Allow normal text to match as wildcard (e.g. "door" -> "*door*")
                    string wildcard = searchText;
                    if (!wildcard.Contains("*") && !wildcard.Contains("?"))
                    {
                        wildcard = "*" + wildcard + "*";
                    }

                    string regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(wildcard).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                    var regex = new System.Text.RegularExpressions.Regex(regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    view.Filter = item =>
                    {
                        var family = item as FamilyItemModel;
                        if (family == null) return false;
                        
                        string origName = family.OriginalName ?? "";
                        string newName = family.NewName ?? "";

                        return regex.IsMatch(origName) || regex.IsMatch(newName);
                    };
                    view.Refresh();
                }
                catch
                {
                    // Ignore regex syntax errors during typing
                }
            }
        }

        private void BtnSelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var fam in Families)
            {
                fam.IsSelected = true;
            }
        }

        private void BtnSelectNone_Click(object sender, RoutedEventArgs e)
        {
            foreach (var fam in Families)
            {
                fam.IsSelected = false;
            }
        }

        private void GroupCheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.CheckBox cb && cb.DataContext is System.Windows.Data.CollectionViewGroup group)
            {
                bool isChecked = cb.IsChecked == true;
                foreach (FamilyItemModel item in group.Items)
                {
                    item.IsSelected = isChecked;
                }
            }
        }
    }

    public class GroupCountConverter : System.Windows.Data.IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (values.Length > 0 && values[0] is System.Windows.Data.CollectionViewGroup group)
            {
                int total = group.ItemCount;
                int selected = group.Items.Cast<FamilyItemModel>().Count(x => x.IsSelected);
                return $"{group.Name} ({selected}/{total})";
            }
            return "";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class GroupIsCheckedConverter : System.Windows.Data.IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (values.Length > 0 && values[0] is System.Windows.Data.CollectionViewGroup group)
            {
                int total = group.ItemCount;
                int selected = group.Items.Cast<FamilyItemModel>().Count(x => x.IsSelected);
                if (selected == total) return true;
                if (selected == 0) return false;
                return null;
            }
            return false;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
