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
        public ObservableCollection<FamilyItemModel> Families { get; set; } = new ObservableCollection<FamilyItemModel>();

        public RenamerWindow(Document doc)
        {
            InitializeComponent();
            _doc = doc;
            dataGridFamilies.ItemsSource = Families;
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
                    NewName = fam.Name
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
            if (dataGridFamilies.ItemsSource == null) return;
            System.ComponentModel.ICollectionView view = System.Windows.Data.CollectionViewSource.GetDefaultView(dataGridFamilies.ItemsSource);
            if (view == null) return;

            string searchText = txtLiveFilter.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                view.Filter = null;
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
                        return regex.IsMatch(family.OriginalName) || regex.IsMatch(family.NewName);
                    };
                }
                catch
                {
                    // Ignore regex syntax errors during typing
                }
            }
        }
    }
}
