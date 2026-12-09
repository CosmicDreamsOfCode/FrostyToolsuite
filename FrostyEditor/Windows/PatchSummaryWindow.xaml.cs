using FrostySdk.Managers;
using System.Windows;
using System.Windows.Controls;
using Frosty.Controls;
using FrostySdk.IO;
using System.IO;
using Frosty.Core.Controls;

namespace FrostyEditor.Windows
{
    /// <summary>
    /// Interaction logic for PatchSummaryWindow.xaml
    /// </summary>
    public partial class PatchSummaryWindow : FrostyDockableWindow
    {
        public PatchSummaryWindow(AssetManagerImportResult result)
        {
            InitializeComponent();

            Loaded += PatchSummaryWindow_Loaded;

            addedEbxList.ItemsSource = result.AddedEbxAssets;
            modifiedEbxList.ItemsSource = result.ModifiedEbxAssets;
            removedEbxList.ItemsSource = result.RemovedEbxAssets;

            addedResList.ItemsSource = result.AddedResAssets;
            modifiedResList.ItemsSource = result.ModifiedResAssets;
            removedResList.ItemsSource = result.RemovedResAssets;

            addedChkList.ItemsSource = result.AddedChkAssets;
            modifiedChkList.ItemsSource = result.ModifiedChkAssets;
            removedChkList.ItemsSource = result.RemovedChkAssets;
        }

        private void PatchSummaryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            int totalCount = 0;
            totalCount += addedEbxList.Items.Count;
            totalCount += modifiedEbxList.Items.Count;
            totalCount += removedEbxList.Items.Count;
            totalCount += addedResList.Items.Count;
            totalCount += modifiedResList.Items.Count;
            totalCount += removedResList.Items.Count;
            totalCount += addedChkList.Items.Count;
            totalCount += modifiedChkList.Items.Count;
            totalCount += removedChkList.Items.Count;
            //totalTextBlock.Text = "Total: " + totalCount;
        }

        private void okayButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void exportButton_Click(object sender, RoutedEventArgs e)
        {
            FrostySaveFileDialog sfd = new FrostySaveFileDialog("Save Patch Summary", "*.txt (Text File)|*.txt", "Patch");
            if (sfd.ShowDialog())
            {
                using (NativeWriter writer = new NativeWriter(new FileStream(sfd.FileName.Replace(".txt", "_ebx.txt"), FileMode.Create)))
                {
                    writer.WriteLine("Added:");
                    foreach (EbxAssetEntry entry in addedEbxList.ItemsSource)
                        writer.WriteLine(entry.Name);
                    writer.WriteLine("Modified:");
                    foreach (EbxAssetEntry entry in modifiedEbxList.ItemsSource)
                        writer.WriteLine(entry.Name);
                    writer.WriteLine("Removed:");
                    foreach (EbxAssetEntry entry in removedEbxList.ItemsSource)
                        writer.WriteLine(entry.Name);
                }

                using (NativeWriter writer = new NativeWriter(new FileStream(sfd.FileName.Replace(".txt", "_res.txt"), FileMode.Create)))
                {
                    writer.WriteLine("Added:");
                    foreach (ResAssetEntry entry in addedResList.ItemsSource)
                        writer.WriteLine(entry.Name);
                    writer.WriteLine("Modified:");
                    foreach (ResAssetEntry entry in modifiedResList.ItemsSource)
                        writer.WriteLine(entry.Name);
                    writer.WriteLine("Removed:");
                    foreach (ResAssetEntry entry in removedResList.ItemsSource)
                        writer.WriteLine(entry.Name);
                }

                using (NativeWriter writer = new NativeWriter(new FileStream(sfd.FileName.Replace(".txt", "_chk.txt"), FileMode.Create)))
                {
                    writer.WriteLine("Added:");
                    foreach (ChunkAssetEntry entry in addedChkList.ItemsSource)
                        writer.WriteLine(entry.Name);
                    writer.WriteLine("Modified:");
                    foreach (ChunkAssetEntry entry in modifiedChkList.ItemsSource)
                        writer.WriteLine(entry.Name);
                    writer.WriteLine("Removed:");
                    foreach (ChunkAssetEntry entry in removedChkList.ItemsSource)
                        writer.WriteLine(entry.Name);
                }

                FrostyMessageBox.Show("Successfully exported Patch Summary", "Frosty Editor");
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (addedEbxList == null || addedResList == null || addedChkList == null)
                return;

            TabControl tc = sender as TabControl;
            TabItem ti = tc.SelectedItem as TabItem;
            string header = ti.Header as string;
            int totalCount = 0;

            totalCount += addedEbxList.Items.Count;
            totalCount += modifiedEbxList.Items.Count;
            totalCount += removedEbxList.Items.Count;
            totalCount += addedResList.Items.Count;
            totalCount += modifiedResList.Items.Count;
            totalCount += removedResList.Items.Count;
            totalCount += addedChkList.Items.Count;
            totalCount += modifiedChkList.Items.Count;
            totalCount += removedChkList.Items.Count;

            //totalTextBlock.Text = "Total: " + totalCount;
        }
    }
}
