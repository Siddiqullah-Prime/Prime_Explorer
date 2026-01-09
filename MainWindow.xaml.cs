using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
//using System.Windows.Shapes;

namespace Prime_Explorer
{
    /// <summary>
    /// Controls for MainWindow.xaml
    /// 
    /// *** XAML VARIABLES USED ***
    /// ## backButton --> Backward navigation button
    /// ## forButton --> Forward navigation button
    /// ## dirPathTextBox --> Directory URL TextBox
    /// ## mainSearchBar --> Search TextBox
    /// 
    /// </summary>
    /// 

    public class myDataItem
    {
        public string Name { get; set; }
        public string Tag { get; set; }
        public string imgPath { get; set; }
    }
    public partial class MainWindow : Window
    {
        public ObservableCollection<myDataItem> dataCollection { get; set; }
        public ObservableCollection<myDataItem> searchCollection { get; set; }
        List<string> clipBoard = new List<string>(),
                     dirPathList = new List<string>(),
                     tempList = new List<string>();
        string[] fileNamewithExt;
        bool ifNav = false, lightMode = true;
        string DCMarker = "";
        //Brush bdflColor, bdfdColor, flColor, fdColor, btnColor, btnBgColor, bgColor, fgColor, icnColor;
        bool searchFlag = false, showHidden = false, showExtension = false;

        public MainWindow()
        {
            InitializeComponent();
            //pickTheme();
            callMainBuild();
            //testFill();
        }

        #region SEARCHBAR FUNCTIONS
        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            searchFlag = true;
            TextBox textbox = sender as TextBox;
            if (textbox.Text == "Search")
                textbox.Text = "";
        }
        private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (searchBar.Text.Length <= 0)
            {
                searchContainerPanel.ItemsSource = null;
                searchContainerPanel.Items.Clear();

                if (searchContainerPanel.Visibility == Visibility.Visible)
                {
                    searchContainerPanel.Visibility = Visibility.Collapsed;
                    itemsContainerPanel.Visibility = Visibility.Visible;
                }
            }
        }
        private void searchBar_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (e.Key == System.Windows.Input.Key.Enter && searchFlag && searchBar.Text.Length > 0)
            {
                searchContainerPanel.ItemsSource = null;
                searchContainerPanel.Items.Clear();

                if(searchContainerPanel.Visibility != Visibility.Visible)
                {
                    searchContainerPanel.Visibility = Visibility.Visible;
                    itemsContainerPanel.Visibility = Visibility.Collapsed;
                }
                globalSearch();
            }
            else if(searchBar.Text.Length <= 0)
            {
                searchContainerPanel.Items.Clear();
                if (searchContainerPanel.Visibility == Visibility.Visible)
                {
                    searchContainerPanel.Visibility = Visibility.Collapsed;
                    itemsContainerPanel.Visibility = Visibility.Visible;
                }
            }
        }
        private void searchBar_LostFocus(object sender, RoutedEventArgs e)
        {
            searchFlag = false;
        }
        #endregion

        void pickTheme()
        {
            if (lightMode)
            {
                //itemsContainerPanel.Background = Brushes.White;
                //bdflColor = Brushes.Blue;
                //bdfdColor = Brushes.Red;
                //flColor = Brushes.Black;
                //fdColor = Brushes.Black;
                //bgColor = Brushes.White;
                //fgColor = Brushes.Black;
                //icnColor = Brushes.Black;
            }
            else
            {
                //itemsContainerPanel.Background = Brushes.Black;
                //bdflColor = Brushes.Blue;
                //bdfdColor = Brushes.Red;
                //flColor = Brushes.White;
                //fdColor = Brushes.White;
                //bgColor = Brushes.Black;
                //fgColor = Brushes.White;
                //icnColor = Brushes.White;
            }
        }

        private void dirPathTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (e.Key == System.Windows.Input.Key.Enter && Path.Exists(textBox.Text)) 
            {
                callMainBuild();
            }
        }

        #region LOGICAL FUNCTIONS
        private void globalSearch()
        {
            tempList.Clear();
            List<string> list = new List<string>();

            searchCollection = new ObservableCollection<myDataItem>();
            string[] dirFiles = Directory.GetFiles(dirPathTextBox.Text);
            string[] dirFolders = Directory.GetDirectories(dirPathTextBox.Text);

            foreach (string dirFolder in dirFolders) 
            {
                list.Add(Path.GetFileName(dirFolder));
            }

            foreach (string searchObj in list)
            {
                if (searchObj.Substring(0, searchObj.Length).ToLower().Contains(searchBar.Text.ToLower()))
                {
                    searchContainerPanel.Visibility = Visibility.Visible;
                    itemsContainerPanel.Visibility = Visibility.Collapsed;
                   
                    //tempList.Add(tBlock.Text);
                    searchCollection.Add(new myDataItem { Name = searchObj, Tag = "Fd", imgPath = @"C:\Users\USER\Downloads\folder.png" });
                }
            }

            list.Clear();
            foreach (string dirFile in dirFiles) 
            {
                list.Add(Path.GetFileName(dirFile));
            }

            foreach(string searchObj in list)
            {
                if (searchObj.Substring(0, searchObj.Length).ToLower().Contains(searchBar.Text.ToLower()))
                {
                    searchContainerPanel.Visibility= Visibility.Visible;
                    itemsContainerPanel.Visibility = Visibility.Collapsed;
                   
                    //tempList.Add(tBlock.Text);
                    searchCollection.Add(new myDataItem { Name = searchObj, Tag = "Fd", imgPath = "" });
                }
            }

            searchContainerPanel.ItemsSource = searchCollection;
            list.Clear();
        }

        private void shareFunc()
        {

        }

        private void copyFunc()
        {
            foreach(myDataItem obj in itemsContainerPanel.Items)
            {
                if (itemsContainerPanel.SelectedItems.Contains(obj))
                {
                    //testList.Items.Add(dirPathTextBox.Text + obj.Name);
                    clipBoard.Add(dirPathTextBox.Text + obj.Name);
                    pasteBtn.Height = 70;
                }
            }
            //File.Copy()
        }

        private void cutFunc() 
        {

        }

        private void deleteFunc()
        {
            if(itemsContainerPanel.SelectedItems.Count > 1)
            {
                MessageBoxResult rslt = MessageBox.Show("Confirm deleting these " + itemsContainerPanel.SelectedItems.Count.ToString() + " items", "Delete " + itemsContainerPanel.SelectedItems.Count.ToString() + " item(s).", MessageBoxButton.YesNo);
                if(rslt == MessageBoxResult.Yes)
                {
                    testList.Visibility = Visibility.Visible;
                    foreach(myDataItem item in itemsContainerPanel.SelectedItems)
                    {
                        if (item.Tag == "Fd")
                            Directory.Delete(dirPathTextBox.Text + item.Name);
                        else
                            File.Delete(dirPathTextBox.Text + item.Name);
                    }
                    callMainBuild();
                }
            }
            else if(itemsContainerPanel.SelectedItems.Count == 1)
            {
                myDataItem item = itemsContainerPanel.SelectedItem as myDataItem;
                MessageBoxResult rslt = MessageBox.Show("Confirm deleting " + item.Name, "Delete " + itemsContainerPanel.SelectedItems.Count.ToString() + " item(s).", MessageBoxButton.YesNo);
                if (rslt == MessageBoxResult.Yes)
                {
                    if (item.Tag == "Fd")
                        Directory.Delete(dirPathTextBox.Text + item.Name);
                    else
                        File.Delete(dirPathTextBox.Text + item.Name);
                }
            }
        }

        private void renameFunc()
        {
            clipBoard.Clear();
            foreach(myDataItem item in itemsContainerPanel.Items)
            {
                if (itemsContainerPanel.SelectedItems.Contains(item))
                {
                    clipBoard.Add(dirPathTextBox.Text + item.Name);
                }
            }
            testList.Items.Clear();
            if(clipBoard.Count == 1)
            {
                testList.Items.Add(Path.GetFileNameWithoutExtension(clipBoard[0]));
                
            }
            else if(clipBoard.Count > 1)
            {
                for(int i = 0; i < clipBoard.Count; i++)
                {
                    testList.Items.Add(Path.GetFileNameWithoutExtension(clipBoard[i]));
                }
            }
            testList.Visibility = Visibility.Visible;
            confirmButton.Visibility = Visibility.Visible;

            renBtn.Visibility = Visibility.Collapsed;
        }

        private void pasteFunc()
        {
            throw new NotImplementedException();
        }
        #endregion
        
        //HANDLES ROUTING OF LOGICAL BUTTON CLICK EVENTS
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ifNav = true;

            Button? btn = sender as Button;

            if(btn.Name == "backBtn")
            {
                    //MessageBox.Show(dirPathList.IndexOf(dirPathTextBox.Text).ToString());
                if (dirPathList.Count > 1 && dirPathList.IndexOf(dirPathTextBox.Text) > 0) 
                {
                    dirPathTextBox.Text = dirPathList[dirPathList.IndexOf(dirPathTextBox.Text) - 1].ToString();
                    callMainBuild();
                }
            }
            else
            {
                if (dirPathList.Count > (dirPathList.IndexOf(dirPathTextBox.Text) + 1))
                {
                    dirPathTextBox.Text = dirPathList[dirPathList.IndexOf(dirPathTextBox.Text) + 1].ToString();
                    callMainBuild();
                }
            }

            ifNav = false;
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            switch (btn.Content.ToString()) 
            {
                case "Share":
                    shareFunc();
                    break;
                case "Copy":
                    copyFunc();
                    break;
                case "Cut":
                    cutFunc();
                    break;
                case "Paste":
                    pasteFunc();
                    break;
                case "Rename":
                    renameFunc();
                    break;
                case "Delete":
                    deleteFunc();
                    break;
                default:
                    break;
            }
        }

        #region MYDATAITEM EVENTS HANDLERS
        private void TextBlock_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //TextBlock textBlock = sender as TextBlock;
            //MessageBox.Show(textBlock.Text);
        }

        void itemDoubleClick(StackPanel grid)
        {
            TextBlock txt = grid.Children[1] as TextBlock;

            if (grid.Parent == itemsContainerPanel)
            {
                if (grid.Tag == "Fd")
                {
                    dirPathTextBox.Text = dirPathTextBox.Text + txt.Text.ToString() + "\\";
                    callMainBuild();
                }
                else
                {
                    Process.Start("explorer", dirPathTextBox.Text + txt.Text.ToString());
                }
            }
            else
            {
                if (grid.Tag == "Fd")
                {
                    dirPathTextBox.Text = dirPathTextBox.Text + txt.Text.ToString() + "\\";
                    searchContainerPanel.Visibility = Visibility.Collapsed;
                    searchFlag = false;
                    callMainBuild();
                    itemsContainerPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    Process.Start("explorer", dirPathTextBox.Text + txt.Text.ToString());
                }
            }
        }

        private void Grid_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //SIMULATE DOUBLE CLICK FUNCTION
            StackPanel grid = sender as StackPanel;
            TextBlock txt = grid.Children[1] as TextBlock;

                if (txt.Text == DCMarker)
                {
                    itemDoubleClick(grid);
                }
                else
                {
                    DCMarker = txt.Text;
                }
            
        }
        #endregion

        void buildTreeList()
        {
            /*if (mylist.Items.Count > 0)
            {
                foreach (Button btn in mylist.Items)
                {
                    btn.Click -= Btn_Click;
                }

                mylist.Items.Clear();
            }*/

            
            try
            {
                //string[] dirFolders = Directory.GetDirectories(dirPathTextBox.Text);

                /*foreach (string dirFolder in dirFolders)
                {
                    mylist.Items.Add(new Button()
                    {
                        Content = Path.GetFileName(dirFolder),
                        Background = Brushes.Transparent,
                        BorderBrush = Brushes.Transparent,
                        Foreground = Brushes.Red,
                    }
                    );
                

                foreach (Button btn in mylist.Items)
                {
                    btn.Click += Btn_Click;
                }*/
            }
            catch (Exception ex)
            {
                //if (ex is Exception)
                //{
                //    dirPathTextBox.Text = dirPathTextBox.Text.Substring(0, dirPathTextBox.Text.Length - 1);
                //    dirPathTextBox.Text = dirPathTextBox.Text.Substring(0, dirPathTextBox.Text.LastIndexOf(@"\")) + @"\";
                //    buildTreeList();
                //    MessageBox.Show(ex.Message.ToString());
                //}
            }
        }

        void buildWrapList()
        {
            if(!ifNav)
                dirPathList.Add(dirPathTextBox.Text);

            if (itemsContainerPanel.Items.Count > 0)
            {
                itemsContainerPanel.ItemsSource = null;
                itemsContainerPanel.Items.Clear();
            }
            //pathList.Clear();


            try
            {
                dataCollection = new ObservableCollection<myDataItem>();
                fileNamewithExt = Directory.GetFiles(dirPathTextBox.Text);
                string[] dirFolders = Directory.GetDirectories(dirPathTextBox.Text);

                foreach (string dirFolder in dirFolders)
                {
                    if (showHidden)
                    {
                        dataCollection.Add(new myDataItem { Name = Path.GetFileName(dirFolder), Tag = "Fd", imgPath = @"C:\Users\USER\Downloads\folder.png" });
                    }
                    else
                    {
                        if(!dirFolder.Substring(0,dirFolder.Length).Contains('$'))
                            dataCollection.Add(new myDataItem { Name = Path.GetFileName(dirFolder), Tag = "Fd", imgPath = @"C:\Users\USER\Downloads\folder.png" });
                    }
                }

                foreach (string dirFile in fileNamewithExt)
                {
                    if(showExtension)
                        dataCollection.Add(new myDataItem { Name = Path.GetFileName(dirFile), Tag = "Fl", imgPath = "" });
                    else
                        dataCollection.Add(new myDataItem { Name = Path.GetFileNameWithoutExtension(dirFile), Tag = "Fl", imgPath = "" });
                }

                itemsContainerPanel.ItemsSource = dataCollection;
                itemsCountLabel.Content = itemsContainerPanel.Items.Count.ToString() + " item(s)";
            }
            catch (Exception ex)
            {
                if (ex is Exception)
                {
                   // dirPathTextBox.Text = dirPathTextBox.Text.Substring(0, dirPathTextBox.Text.Length - 1);
                   // dirPathTextBox.Text = dirPathTextBox.Text.Substring(0, dirPathTextBox.Text.LastIndexOf(@"\")) + @"\";
                    buildWrapList();
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            myDataItem itm = itemsContainerPanel.SelectedItem as myDataItem;
            string extName = "";

            if(itm.Tag == "Fd")
            {
                if (Path.Exists(clipBoard[0]))
                    Directory.Move(clipBoard[0], clipBoard[0].Substring(0, clipBoard[0].LastIndexOf("\\")) + "\\" + testList.Items[0].ToString());
            }
            else
            {
                if (File.Exists(clipBoard[0]))
                {
                    extName = Path.GetExtension(clipBoard[0]);
                    File.Move(clipBoard[0], clipBoard[0].Substring(0, clipBoard[0].LastIndexOf("\\")) + "\\" + testList.Items[0].ToString() + extName);
                }
            }
            
            callMainBuild();
        }

        private void itemsContainerPanel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            testList.Visibility = Visibility.Collapsed;
            confirmButton.Visibility = Visibility.Collapsed;

            renBtn.Visibility = Visibility.Visible;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;

            if(navMidRow.ActualHeight == 50)
            {
                navMidRow.Height = new GridLength(0);
            }
            else
            {
                navMidRow.Height = new GridLength(50);
            }
        }

        void callMainBuild()
        {
            //buildTreeList();
            buildWrapList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            buildThisPCMenu();
        }

        void buildThisPCMenu()
        {
            itemsContainerPanel.ItemsSource = null;
            itemsContainerPanel.Items.Clear();
            DriveInfo[] conDrives = DriveInfo.GetDrives();

            /////////////////////////////////////
            ///
            long freeSpace;
            foreach (DriveInfo obj in conDrives)
            {
                Button btn = new Button();
                TextBlock tBlock = new TextBlock();
                Border img = new Border();
                StackPanel gridObj = new StackPanel() { 
                    Height = 120,
                    Width = 300,
                    Margin = new Thickness(2),
                    Orientation = Orientation.Horizontal,
                };


                img.Background = Brushes.Black;
                img.Width = 100;
                img.Height = 100;
                img.Margin = new Thickness(5);

                tBlock.Background = Brushes.Pink;
                //tBlock.HorizontalAlignment = HorizontalAlignment.Stretch;

                gridObj.Children.Add(img);
                gridObj.Children.Add(tBlock);
            
                btn.BorderThickness = new Thickness(2);
                btn.BorderBrush = Brushes.Red;
                btn.Margin = new Thickness(5,5,0,0);
                btn.Width = 300;
                btn.Background = Brushes.Transparent;

                freeSpace = (conDrives[0].TotalSize)/1000000000;
                tBlock.Text = obj.Name.ToString();

                btn.Content = gridObj;

                itemsContainerPanel.Items.Add(btn);
            }
        }

    }
}