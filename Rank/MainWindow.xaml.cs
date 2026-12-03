using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RankSort
{
    public partial class MainWindow : Window
    {
        private VM vm = new VM();
        private ImageItem dragItem;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void ImageMouseDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            if (border?.Tag is ImageItem item)
            {
                // 鼠标中键标记
                if (e.MiddleButton == MouseButtonState.Pressed)
                {
                    item.IsMarked = !item.IsMarked;
                    e.Handled = true;
                }
            }
        }

        private void WaitingDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                foreach (string f in (string[])e.Data.GetData(DataFormats.FileDrop))
                {
                    if (IsImage(f))
                    {
                        vm.Waiting.Add(new ImageItem(f));
                    }
                }
            }
        }

        private void WaitingDragEnter(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private void RankDrop(object sender, DragEventArgs e)
        {
            if (dragItem != null)
            {
                RemoveItem(dragItem);

                if (sender == RankHang) vm.Hang.Add(dragItem);
                else if (sender == RankTop) vm.Top.Add(dragItem);
                else if (sender == RankElite) vm.Elite.Add(dragItem);
                else if (sender == RankNPC) vm.NPC.Add(dragItem);
                else if (sender == RankLame) vm.Lame.Add(dragItem);

                dragItem = null;
            }
            e.Handled = true;
        }

        private void RankDragEnter(object sender, DragEventArgs e)
        {
            e.Effects = dragItem != null ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void RemoveImage(object sender, MouseButtonEventArgs e)
        {
            if (((Border)sender).Tag is ImageItem item)
            {
                RemoveItem(item);
            }
        }

        private void StartDrag(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                var border = sender as Border;
                if (border?.Tag is ImageItem item)
                {
                    dragItem = item;
                    DragDrop.DoDragDrop(border, item, DragDropEffects.Move);
                    dragItem = null;
                }
            }
        }

        private void RemoveItem(ImageItem item)
        {
            if (item == null) return;
            vm.Waiting.Remove(item);
            vm.Hang.Remove(item);
            vm.Top.Remove(item);
            vm.Elite.Remove(item);
            vm.NPC.Remove(item);
            vm.Lame.Remove(item);
        }

        private bool IsImage(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            return new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" }.Contains(ext);
        }
    }

    public class VM
    {
        public ObservableCollection<ImageItem> Waiting { get; set; } = new ObservableCollection<ImageItem>();
        public ObservableCollection<ImageItem> Hang { get; set; } = new ObservableCollection<ImageItem>();
        public ObservableCollection<ImageItem> Top { get; set; } = new ObservableCollection<ImageItem>();
        public ObservableCollection<ImageItem> Elite { get; set; } = new ObservableCollection<ImageItem>();
        public ObservableCollection<ImageItem> NPC { get; set; } = new ObservableCollection<ImageItem>();
        public ObservableCollection<ImageItem> Lame { get; set; } = new ObservableCollection<ImageItem>();
    }

    public class ImageItem : System.ComponentModel.INotifyPropertyChanged
    {
        public string FilePath { get; set; }
        private bool _isMarked;

        public bool IsMarked
        {
            get => _isMarked;
            set
            {
                if (_isMarked != value)
                {
                    _isMarked = value;
                    OnPropertyChanged(nameof(IsMarked));
                }
            }
        }

        public ImageItem(string path) => FilePath = path;

        private BitmapImage _imageSource;
        public BitmapImage ImageSource
        {
            get
            {
                if (_imageSource == null && !string.IsNullOrEmpty(FilePath))
                {
                    try
                    {
                        _imageSource = new BitmapImage();
                        _imageSource.BeginInit();
                        _imageSource.UriSource = new Uri(FilePath);
                        _imageSource.CacheOption = BitmapCacheOption.OnLoad;
                        _imageSource.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                        _imageSource.EndInit();
                        _imageSource.Freeze();
                    }
                    catch { }
                }
                return _imageSource;
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
        }
    }

    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? new SolidColorBrush(Colors.Red) : new SolidColorBrush(Colors.LightGray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}