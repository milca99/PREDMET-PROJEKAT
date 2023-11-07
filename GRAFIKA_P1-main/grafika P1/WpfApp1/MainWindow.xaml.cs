using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using WpfApp1.Model;
using Brushes = System.Drawing.Brushes;
using Pen = System.Drawing.Pen;
using Point = WpfApp1.Model.Point;
using Size = System.Drawing.Size;
using System.Xml.Serialization;
using System.IO;
using System.Collections.ObjectModel;
using System.Threading;
using System.Windows.Media.Animation;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string checkedType;
        bool connections = false;
        bool lines = false;
        bool resistance = false;
        bool switchClicked = false;
        public static bool toChangeColor = false;
        bool modelLoaded = false;
        bool colorClicked = false;

        public static System.Windows.Media.Color switchCol;
        public static System.Windows.Media.Color subCol;
        public static System.Windows.Media.Color nodeCol;

        public static string switchPic = "";
        public static string subPic = "";
        public static string nodePic = "";

        public static bool switchC = false;
        public static bool subC = false;
        public static bool nodeC = false;

        System.Windows.Media.Brush brushFirst;
        System.Windows.Media.Brush brushSecond;

        public static bool animationCol = false;
        public static System.Windows.Media.Color animationColor;
        public static int size = 2;
        public static int duration = 1;
        BFS bfs = new BFS();
        List<Tuple<long, long>> drawnLines = new List<Tuple<long, long>>();
        List<Polyline> polylines = new List<Polyline>();
        public string[,] LinesMatrix = new string[200, 200];

        Dictionary<long, LineEntity> dictionaryLines = new Dictionary<long, LineEntity>();
        List<KeyValuePair<long, LineEntity>>sortedLines = new List<KeyValuePair<long, LineEntity>>();
        public static PointCollection points = new PointCollection();
        Dictionary<string, object> drawings = new Dictionary<string, object>();
        public double noviX, noviY;
        Dictionary<long, NodeEntity> nodeEntities = new Dictionary<long, NodeEntity>();
        Dictionary<long, SubstationEntity> substationEntities = new Dictionary<long, SubstationEntity>();
        Dictionary<long, SwitchEntity> switchEntites = new Dictionary<long, SwitchEntity>();
        Dictionary<long, Tuple<LineEntity, Polyline>> lineEntities = new Dictionary<long, Tuple<LineEntity, Polyline>>();
        Dictionary<long, int> powerEntities = new Dictionary<long, int>();
        Dictionary<long, Tuple<PowerEntity, System.Windows.Shapes.Ellipse>> drawnEntities = new Dictionary<long, Tuple<PowerEntity, System.Windows.Shapes.Ellipse>>();
        Dictionary<long, List<Ellipse>> intersections = new Dictionary<long, List<Ellipse>>();
        Dictionary<long, Tuple<string, object>> dictionaryNodes = new Dictionary<long, Tuple<string, object>>();
        public long[,]  CanvasMatrix = new long[200, 200];

        Dictionary<long, Node> nodes = new Dictionary<long, Node>();
        NetworkModel networkModel;
        List<UIElement> itemstoremove = new List<UIElement>();
        bool undo = false;
        bool redo = true;
        Div[,] divs;
        double divSize = 3;
        int divCountX;
        int divCountY;
        double stepX;
        double stepY;
        double minimumX;
        double maksimumX;
        double minimumY;
        double maksimumY;
        public static UIElement ellipseDrawing = null;
        public static UIElement textDrawing = null;
        public static UIElement polygonDrawing = null;
        UIElement undoedElement = null;
        string redFlag1 = null;
        string redFlag2 = null;
        string redFlagType1 = "";
        string redFlagType2 = "";
        private List<System.Windows.Point> polygonPoints = new List<System.Windows.Point>();
        public MainWindow()
        {
            InitializeComponent();
            divCountX = (int)(Math.Floor(canvasMap.Width / divSize));
            divCountY = (int)(Math.Floor(canvasMap.Height / divSize));
            divs = new Div[divCountX,divCountY];
        }

		private void LoadButton_Click(object sender, RoutedEventArgs e)
		{
            LoadFromXml();
            FillMatrix();
            MakeLines();
            DrawLines();
            DrawIntersections();
            DrawNodes();
            if (toChangeColor)
            {
                coloringEntities();
                toChangeColor = false;
            }
            modelLoaded = true;
        }

        public void FillMatrix()
        {
            foreach (var el in dictionaryNodes.Values)
            {
                PowerEntity powEntity;
                if (el.Item1.Equals("substation"))
                {
                    powEntity = (SubstationEntity)el.Item2;

                }
                else if (el.Item1.Equals("switch"))
                {
                    powEntity = (SwitchEntity)el.Item2;

                }
                else
                {
                    powEntity = (NodeEntity)el.Item2;
                }

                int x = Scale(powEntity.X, minimumX, maksimumX);
                int y = Scale(powEntity.Y, minimumY, maksimumY);
                int row = 199 - y;
                int column = x;

                if (CanvasMatrix[row, column] == 0)
                {
                    CanvasMatrix[row, column] = powEntity.Id;
                    powEntity.MatrixRow = row;
                    powEntity.MatrixColumn = column;
                }
                else
                {
                    Tuple<int, int> freeSpace = FindFreeSpace(row, column);
                    int rowDifference = row - freeSpace.Item1;
                    int columnDifference = column - freeSpace.Item2;
                    x -= columnDifference;
                    y += rowDifference;

                    CanvasMatrix[freeSpace.Item1, freeSpace.Item2] = powEntity.Id;
                    powEntity.MatrixRow = freeSpace.Item1;
                    powEntity.MatrixColumn = freeSpace.Item2;
                }

                powEntity.CanvasX = x * 5;
                powEntity.CanvasY = 995 - y * 5;

            }
        }

        Tuple<int, int> FindFreeSpace(int row, int column)
        {

            for (int d = 1; d < 199; d++)
            {
                for (int i = 0; i < d + 1; i++)
                {
                    int x1 = column - d + i;
                    int y1 = row - i;

                    if (x1 < 200 && x1 >= 0 && y1 < 200 && y1 >= 0)
                    {
                        if (CanvasMatrix[y1, x1] == 0)
                        {
                            return new Tuple<int, int>(y1, x1);
                        }
                    }

                    int x2 = column + d - i;
                    int y2 = row + i;
                    if (x2 < 200 && x2 >= 0 && y2 < 200 && y2 >= 0)
                    {
                        if (CanvasMatrix[y2, x2] == 0)
                        {
                            return new Tuple<int, int>(y2, x2);
                        }
                    }
                }


                for (int i = 1; i < d; i++)
                {
                    int x1 = column - i;
                    int y1 = row + d - i;

                    if (x1 < 200 && x1 >= 0 && y1 < 200 && y1 >= 0)
                    {
                        if (CanvasMatrix[y1, x1] == 0)
                        {
                            return new Tuple<int, int>(y1, x1);
                        }
                    }
                    int x2 = column + i;
                    int y2 = row - d + i;

                    if (x2 < 200 && x2 >= 0 && y2 < 200 && y2 >= 0)
                    {
                        if (CanvasMatrix[y2, x2] == 0)
                        {
                            return new Tuple<int, int>(y2, x2);
                        }
                    }
                }
            }
            return null;
        }

        private void DrawNodes()
        {
            foreach (var el in dictionaryNodes.Values)
            {

                if (el.Item1.Equals("substation"))
                {
                    SubstationEntity subEntity = (SubstationEntity)el.Item2;
                    Ellipse myEllipse = new Ellipse();
                    myEllipse.Uid = subEntity.Id.ToString();
                    myEllipse.Width = 3;
                    myEllipse.Height = 3;
                    myEllipse.StrokeThickness = 1;
                    myEllipse.Stroke = System.Windows.Media.Brushes.Blue;
                    myEllipse.Fill = System.Windows.Media.Brushes.Blue;

                    ToolTip toolTip = new ToolTip();
                    toolTip.Content = "Substation\nID: " + subEntity.Id + "  Name: " + subEntity.Name;
                    toolTip.Background = System.Windows.Media.Brushes.Black;
                    toolTip.Foreground = System.Windows.Media.Brushes.White;
                    toolTip.Padding = new Thickness(10);

                    myEllipse.ToolTip = toolTip;
                    myEllipse.Name = "_" + subEntity.Id.ToString();

                    canvasMap.Children.Add(myEllipse);
                    Canvas.SetTop(myEllipse, subEntity.CanvasY);
                    Canvas.SetLeft(myEllipse, subEntity.CanvasX);
                    drawnEntities.Add(subEntity.Id, new Tuple<PowerEntity, System.Windows.Shapes.Ellipse>(subEntity, myEllipse));
                    powerEntities.Add(subEntity.Id, 0);

                }
                if (el.Item1.Equals("switch"))
                {
                    SwitchEntity switchEntity = (SwitchEntity)el.Item2;
                    Ellipse myEllipse = new Ellipse();
                    myEllipse.Uid = switchEntity.Id.ToString();
                    myEllipse.Width = 3;
                    myEllipse.Height = 3;
                    myEllipse.StrokeThickness = 1;
                    myEllipse.Stroke = System.Windows.Media.Brushes.Pink;
                    myEllipse.Fill = System.Windows.Media.Brushes.Pink;

                    ToolTip toolTip = new ToolTip();
                    toolTip.Content = "Switch\nID: " + switchEntity.Id + "  Name: " + switchEntity.Name + "\nStatus: " + switchEntity.Status;
                    toolTip.Background = System.Windows.Media.Brushes.Black;
                    toolTip.Foreground = System.Windows.Media.Brushes.White;
                    toolTip.Padding = new Thickness(10);

                    myEllipse.ToolTip = toolTip;
                    myEllipse.Name = "_" + switchEntity.Id.ToString();


                    canvasMap.Children.Add(myEllipse);
                    Canvas.SetTop(myEllipse, switchEntity.CanvasY);
                    Canvas.SetLeft(myEllipse, switchEntity.CanvasX);
                    drawnEntities.Add(switchEntity.Id, new Tuple<PowerEntity, System.Windows.Shapes.Ellipse>(switchEntity, myEllipse));
                    powerEntities.Add(switchEntity.Id, 0);

                }
                if (el.Item1.Equals("node"))
                {
                    NodeEntity nodeEntity = (NodeEntity)el.Item2;
                    Ellipse myEllipse = new Ellipse();
                    myEllipse.Uid = nodeEntity.Id.ToString();
                    myEllipse.Width = 3;
                    myEllipse.Height = 3;
                    myEllipse.StrokeThickness = 1;
                    myEllipse.Stroke = System.Windows.Media.Brushes.Green;
                    myEllipse.Fill = System.Windows.Media.Brushes.Green;

                    ToolTip toolTip = new ToolTip();
                    toolTip.Content = "Node\nID: " + nodeEntity.Id + "  Name: " + nodeEntity.Name;
                    toolTip.Background = System.Windows.Media.Brushes.Black;
                    toolTip.Foreground = System.Windows.Media.Brushes.White;
                    toolTip.Padding = new Thickness(10);

                    myEllipse.ToolTip = toolTip;
                    myEllipse.Name = "_" + nodeEntity.Id.ToString();

                    canvasMap.Children.Add(myEllipse);
                    Canvas.SetTop(myEllipse, nodeEntity.CanvasY);
                    Canvas.SetLeft(myEllipse, nodeEntity.CanvasX);
                    drawnEntities.Add(nodeEntity.Id, new Tuple<PowerEntity, System.Windows.Shapes.Ellipse>(nodeEntity, myEllipse));
                    powerEntities.Add(nodeEntity.Id, 0);


                }

            }
        }

        public void LoadFromXml()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(NetworkModel));
            StreamReader reader = new StreamReader("Geographic.xml");
             networkModel = (NetworkModel)serializer.Deserialize(reader);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load("Geographic.xml");

            XmlNodeList nodeList;



            foreach (SubstationEntity ss in networkModel.Substations)
            {
                ToLatLon(ss.X, ss.Y, 34, out noviX, out noviY);
                ss.X = noviX;
                ss.Y = noviY;
                dictionaryNodes.Add(ss.Id, new Tuple<string, object>("substation", ss));
            }
            maksimumX = networkModel.Substations.Max(x => x.X);
            minimumX = networkModel.Substations.Min(x => x.X);
            maksimumY = networkModel.Substations.Max(x => x.Y);
            minimumY = networkModel.Substations.Min(x => x.Y);
            foreach (NodeEntity n in networkModel.Nodes)
            {
                ToLatLon(n.X, n.Y, 34, out noviX, out noviY);
                n.X = noviX;
                n.Y = noviY;
                dictionaryNodes.Add(n.Id, new Tuple<string, object>("node", n));

            }
            double pom = networkModel.Nodes.Min(x => x.X);
            minimumX = (pom < minimumX) ? pom : minimumX;
            pom = networkModel.Nodes.Max(x => x.X);
            maksimumX = (pom > maksimumX) ? pom : maksimumX;
            pom = networkModel.Nodes.Max(x => x.Y);
            maksimumY = (pom > maksimumY) ? pom : maksimumY;
            pom = networkModel.Nodes.Min(x => x.Y);
            minimumY = (pom < minimumY) ? pom : minimumY;
            foreach (SwitchEntity s in networkModel.Switches)
            {
                ToLatLon(s.X, s.Y, 34, out noviX, out noviY);
                s.X = noviX;
                s.Y = noviY;
                dictionaryNodes.Add(s.Id, new Tuple<string, object>("switch", s));

            }
            pom = networkModel.Switches.Min(x => x.X);
            minimumX = (pom < minimumX) ? pom : minimumX;
            pom = networkModel.Switches.Max(x => x.X);
            maksimumX = (pom > maksimumX) ? pom : maksimumX;
            pom = networkModel.Switches.Max(x => x.Y);
            maksimumY = (pom > maksimumY) ? pom : maksimumY;
            pom = networkModel.Switches.Min(x => x.Y);
            minimumY = (pom < minimumY) ? pom : minimumY;
            stepX = (maksimumX - minimumX) / canvasMap.Width;
            stepY = (maksimumY - minimumY) / canvasMap.Height;

            foreach (var lineEnt in networkModel.Lines)
            {                
                dictionaryLines.Add(lineEnt.Id, lineEnt);
            }


        }

        private void SortDictionaryLinesByLength()
        {
            sortedLines = dictionaryLines.ToList();

            foreach (LineEntity line in dictionaryLines.Values)
            {
                Tuple<int, int> point1 = GetMatrixPos(line.FirstEnd);
                Tuple<int, int> point2 = GetMatrixPos(line.SecondEnd);

                if (point1 != null && point2 != null)
                {
                    double length = Math.Sqrt(Math.Pow(Math.Abs(point2.Item1 - point1.Item1), 2) + Math.Pow(Math.Abs(point2.Item2 - point1.Item2), 2));
                    line.Length = length;
                }

            }
            sortedLines.Sort((p, q) => p.Value.Length.CompareTo(q.Value.Length));
        }

        private Tuple<int, int> GetMatrixPos(long nodeId)
        {
            foreach (var el in dictionaryNodes.Values)
            {
                if (((PowerEntity)el.Item2).Id == nodeId)
                {
                    return new Tuple<int, int>(((PowerEntity)el.Item2).MatrixColumn, ((PowerEntity)el.Item2).MatrixRow);
                }
            }
            return null;
        }

        private bool AlreadyDrawn(long firstNodeId, long secondNodeId)
        {
            foreach (var line in drawnLines)
            {
                if ((line.Item1 == firstNodeId && line.Item2 == secondNodeId) || (line.Item2 == firstNodeId && line.Item1 == secondNodeId))
                {
                    return true;
                }
            }
            return false;
        }

        private void MakeLines()
        {
            SortDictionaryLinesByLength();

            foreach (var keyValuePair in sortedLines)
            {
                LineEntity line = keyValuePair.Value;
                if (dictionaryNodes.ContainsKey(line.FirstEnd) && dictionaryNodes.ContainsKey(line.SecondEnd))
                {
                    if (!AlreadyDrawn(line.FirstEnd, line.SecondEnd))
                    {
                        Polyline myPolyline = new Polyline();
                        myPolyline.Stroke = System.Windows.Media.Brushes.Gray;
                        myPolyline.StrokeThickness = 1;
                        myPolyline.Name = "_" + line.Id.ToString();

                        Tuple<int, int> point1position = GetMatrixPos(line.FirstEnd);
                        Tuple<int, int> point2position = GetMatrixPos(line.SecondEnd);

                        int EllipseSide = 3;
                        double lineOffset = EllipseSide / 2 + 0.5;

                        PointCollection myPointCollection = new PointCollection();

                        var pathPoints = bfs.GetNoIntersectionPath(new Tuple<int, int>(point1position.Item1, point1position.Item2), new Tuple<int, int>(point2position.Item1, point2position.Item2));

                        foreach (Tuple<int, int> point in pathPoints)
                        {
                            myPointCollection.Add(new System.Windows.Point(point.Item1 * 5 + lineOffset, point.Item2 * 5 + lineOffset));

                        }
                        myPolyline.Points = myPointCollection;

                        ToolTip toolTip = new ToolTip();
                        toolTip.Content = "Line\nID: " + line.Id + "  Name: " + line.Name;
                        toolTip.Background = System.Windows.Media.Brushes.Black;
                        toolTip.Foreground = System.Windows.Media.Brushes.White;
                        toolTip.Padding = new Thickness(10);

                        myPolyline.ToolTip = toolTip;
                        myPolyline.Uid = line.Id.ToString();

                        myPolyline.AddHandler(MouseRightButtonDownEvent, new RoutedEventHandler(Line_Click));
                        //myPolyline.MouseLeftButtonDown += MouseLeftClickLine;
                        //myPolyline.MouseEnter += ShowToolTip;

                        polylines.Add(myPolyline);
                        drawnLines.Add(new Tuple<long, long>(line.FirstEnd, line.SecondEnd));
                        lineEntities.Add(line.Id, new Tuple<LineEntity, Polyline>(line, myPolyline));

                    }
                }

            }

        }

        private bool ExistsLine(System.Windows.Point point)
        {

            if (LinesMatrix[(int)(point.X - 2.5) / 5, (int)((995 - (point.Y - 2.5)) / 5)] != null)
                return true;

            return false;
        }

        private void DrawLines()
        {
            List<Polyline> sortedList = polylines.OrderBy(p => p.Points.Count).ToList<Polyline>();
            List<Polyline> secondLines = new List<Polyline>();

            bool lineExists;
            foreach (Polyline polyline in sortedList)
            {
                lineExists = false;
                for (int i = 1; i < polyline.Points.Count - 1; i++)
                {
                    if (ExistsLine(polyline.Points[i]))
                    {
                        lineExists = true;
                        break;
                    }
                }

                if (!lineExists)
                {
                    FillLinesMatrix(polyline);
                    canvasMap.Children.Add(polyline);

                }
                else
                {
                    secondLines.Add(polyline);
                }
            }

            foreach (Polyline line in secondLines)
            {
                canvasMap.Children.Add(line);

                for (int i = 1; i < line.Points.Count - 1; i++)
                {
                    if ((ExistsLine(line.Points[i]) && !ExistsLine(line.Points[i + 1])) || (ExistsLine(line.Points[i]) && !ExistsLine(line.Points[i - 1])))
                    {
                        MakeIntersection(line.Name.Split('_')[1], line.Points[i]);
                    }
                }
                FillLinesMatrix(line);
            }

        }

        private int Scale(double value, double min, double max)
        {
            return (int)((double)(value - min) / (max - min) * 199);
        }

        private void MakeIntersection(string id, System.Windows.Point point)
        {
            Ellipse ellipse = new Ellipse();
            ellipse.Width = 3;
            ellipse.Height = 3;
            ellipse.Stroke = System.Windows.Media.Brushes.Purple;
            ellipse.StrokeThickness = 0.7;
            ellipse.Fill = System.Windows.Media.Brushes.Transparent;

            int x = (int)(point.X - 1.5);
            int y = (int)(995 - (point.Y - 1.5));
            ellipse.Name = "_" + x.ToString() + "X" + y.ToString();

            Canvas.SetTop(ellipse, 995 - y);
            Canvas.SetLeft(ellipse, x);

            //ellipse.MouseLeftButtonDown += MouseLeftClickIntersection;
            //ellipse.MouseEnter += ShowToolTip;
            if (!intersections.ContainsKey(long.Parse(id)))
            {
                intersections.Add(long.Parse(id), new List<Ellipse>());
            }else if (intersections[long.Parse(id)] == null)
                intersections[long.Parse(id)] = new List<Ellipse>();
            intersections[long.Parse(id)].Add(ellipse);

        }
        private void DrawIntersections()
        {
            foreach (var item in intersections.Values)
            {
                foreach (var e in item)
                {
                    canvasMap.Children.Add(e);
                }
            }
        }

        private void FillLinesMatrix(Polyline line)
        {
            foreach (System.Windows.Point point in line.Points)
            {
                LinesMatrix[(int)(point.X - 2.5) / 5, (int)((995 - (point.Y - 2.5)) / 5)] += line.Name;
            }
        }

        private void Line_Click(object sender, RoutedEventArgs e)
        {
            if (redFlag1 != null && redFlag2 != null)
            {
                foreach (UIElement ui in canvasMap.Children)
                {
                    if (ui.Uid == redFlag1)
                    {
                        ((Ellipse)ui).Height = 3;
                        ((Ellipse)ui).Width = 3;
                        ((Ellipse)ui).Stroke = brushFirst;
                        ((Ellipse)ui).Fill = brushFirst;
                        redFlagType1 = "";
                        redFlag1 = null;

                    }
                    if (ui.Uid == redFlag2)
                    {
                        ((Ellipse)ui).Height = 3;
                        ((Ellipse)ui).Width = 3;

                        ((Ellipse)ui).Stroke = brushSecond;
                        ((Ellipse)ui).Fill = brushSecond;

                        redFlag2 = null;
                        redFlagType2 = "";
                    }
                }
            }
            else
            {
                Polyline pl = (Polyline)e.OriginalSource;
                LineEntity line = null;
                foreach (LineEntity le in networkModel.Lines)
                {
                    if (le.Id.ToString() == pl.Uid)
                    {
                        line = le;
                        break;
                    }
                }
                if (line != null)
                {
                    PowerEntity pe1 = dictionaryNodes[line.FirstEnd].Item2 as PowerEntity;
                    PowerEntity pe2 = dictionaryNodes[line.SecondEnd].Item2 as PowerEntity;
                    foreach (UIElement ui in canvasMap.Children)
                    {
                        if (ui.Uid == pe1.Id.ToString())
                        {
                            brushFirst = ((Ellipse)ui).Fill;

                            if (animationCol)
                            {
                                var converter = new System.Windows.Media.BrushConverter();
                                var brush = (System.Windows.Media.Brush)converter.ConvertFromString(animationColor.ToString());

                                ((Ellipse)ui).Fill = brush;
                                ((Ellipse)ui).Stroke = brush;
                                redFlag1 = ui.Uid;
                            }
                            else
                            {
                                ((Ellipse)ui).Fill = System.Windows.Media.Brushes.Red;
                                ((Ellipse)ui).Stroke = System.Windows.Media.Brushes.Red;
                                redFlag1 = ui.Uid;
                            }
                            

                            DoubleAnimation animation = new DoubleAnimation();
                            animation.From = 1;
                            animation.To = size;
                            animation.Duration = new Duration(TimeSpan.FromSeconds(duration));
                            animation.AutoReverse = true;

                            var ellipse = (Ellipse)ui;

                            ScaleTransform st = new ScaleTransform();

                            st.CenterX = 1.5;
                            st.CenterY = 1.5;

                            ellipse.RenderTransform = st;

                            st.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
                            st.BeginAnimation(ScaleTransform.ScaleYProperty, animation);

                        }
                        else if (ui.Uid == pe2.Id.ToString())
                        {
                            brushSecond = ((Ellipse)ui).Fill;
                            if ((((Ellipse)ui).Fill) == System.Windows.Media.Brushes.Pink)
                                redFlagType2 = "pink";
                            else if ((((Ellipse)ui).Fill) == System.Windows.Media.Brushes.Green)
                                redFlagType2 = "green";
                            else if ((((Ellipse)ui).Fill) == System.Windows.Media.Brushes.Blue)
                                redFlagType2 = "blue";

                            if (animationCol)
                            {
                                var converter = new System.Windows.Media.BrushConverter();
                                var brush = (System.Windows.Media.Brush)converter.ConvertFromString(animationColor.ToString());

                                ((Ellipse)ui).Fill = brush;
                                ((Ellipse)ui).Stroke = brush;
                                redFlag2 = ui.Uid;
                            }
                            else
                            {
                                ((Ellipse)ui).Fill = System.Windows.Media.Brushes.Red;
                                ((Ellipse)ui).Stroke = System.Windows.Media.Brushes.Red;
                                redFlag2 = ui.Uid;
                            }

                            DoubleAnimation animation = new DoubleAnimation();
                            animation.From = 1;
                            animation.To = size;
                            animation.Duration = new Duration(TimeSpan.FromSeconds(duration));
                            animation.AutoReverse = true;

                            var ellipse = (Ellipse)ui;

                            ScaleTransform st = new ScaleTransform();

                            st.CenterX = 1.5;
                            st.CenterY = 1.5;

                            ellipse.RenderTransform = st;

                            st.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
                            st.BeginAnimation(ScaleTransform.ScaleYProperty, animation);

                        }
                    }
                }
            }
            
        }
        public void Edit_Ellipse(object sender, RoutedEventArgs e)
        {
            Canvas c = (Canvas)(((Ellipse)e.OriginalSource).Parent);
           
            Elipse window = new Elipse(new System.Windows.Point(-100,-100), c);
            window.ShowDialog();
            if(ellipseDrawing!=null)
            {
                ellipseDrawing.AddHandler(MouseLeftButtonDownEvent, new RoutedEventHandler(Edit_Ellipse));
               // c = (Canvas)ellipseDrawing;
               ((Ellipse)(c.Children[0])).Fill= ((Ellipse)((Canvas)ellipseDrawing).Children[0]).Fill;
                ((Ellipse)(c.Children[0])).Stroke = ((Ellipse)((Canvas)ellipseDrawing).Children[0]).Stroke;
                ((Ellipse)(c.Children[0])).StrokeThickness = ((Ellipse)((Canvas)ellipseDrawing).Children[0]).StrokeThickness;
                for (int i=0;i<canvasMap.Children.Count;i++)
                {
                    if (canvasMap.Children[i].Uid == ellipseDrawing.Uid)
                    {
                        //((Ellipse)(((Canvas)((Canvas)canvasMap.Children[i])).Children[0])).Fill = ((Ellipse)((Canvas)ellipseDrawing).Children[0]).Fill;
                        //((Ellipse)(((Canvas)((Canvas)canvasMap.Children[i])).Children[0])).Stroke = ((Ellipse)((Canvas)ellipseDrawing).Children[0]).Stroke;
                        //((Ellipse)(((Canvas)((Canvas)canvasMap.Children[i])).Children[0])).StrokeThickness = ((Ellipse)((Canvas)ellipseDrawing).Children[0]).StrokeThickness;
                        //canvasMap.Children[i] = c;
                        break;
                    }
                }
                ellipseDrawing = null;
            }
            
        }
        public void Edit_Text(object sender,RoutedEventArgs e)
        {
            TextBlock tb =(TextBlock)e.OriginalSource;
            Label c = new Label();
            c.Uid = tb.Uid;
            c.Margin = tb.Margin;
            c.Content = tb.Text;
            c.Foreground = tb.Foreground;
            c.FontSize = tb.FontSize;
            Text window = new Text(new System.Windows.Point(-100, -100), c);
            window.ShowDialog();
            if (textDrawing != null)
            {
                textDrawing.AddHandler(MouseLeftButtonDownEvent, new RoutedEventHandler(Edit_Text));
                for (int i = 0; i < canvasMap.Children.Count; i++)
                {
                    if (canvasMap.Children[i].Uid == textDrawing.Uid)
                    {
                        ((Label)(((Canvas)canvasMap).Children[i])).Foreground = ((Label)textDrawing).Foreground;/////Nece da kastuje u label jer je tipa border 
                        ((Label)(((Canvas)canvasMap).Children[i])).FontSize = ((Label)textDrawing).FontSize;
                        break;
                    }
                }
                textDrawing = null;
            }
        }
        public void Edit_Polygon(object sender, RoutedEventArgs e)
        {
            Canvas c = (Canvas)(((Polygon)e.OriginalSource).Parent);

            PolygonW window = new PolygonW(new System.Windows.Point(-100, -100), c,new System.Collections.Generic.List<System.Windows.Point>());
            window.ShowDialog();
            if (polygonDrawing != null)
            {
                ((Polygon)(c.Children[0])).Fill = ((Polygon)((Canvas)polygonDrawing).Children[0]).Fill;
                ((Polygon)(c.Children[0])).Stroke = ((Polygon)((Canvas)polygonDrawing).Children[0]).Stroke;
                ((Polygon)(c.Children[0])).StrokeThickness = ((Polygon)((Canvas)polygonDrawing).Children[0]).StrokeThickness;
                polygonDrawing.AddHandler(MouseLeftButtonDownEvent, new RoutedEventHandler(Edit_Polygon));
                for (int i = 0; i < canvasMap.Children.Count; i++)
                {
                    if (canvasMap.Children[i].Uid == polygonDrawing.Uid)
                    {
                        //((Polygon)((((Canvas)((canvasMap.Children[i])))).Children[0])).Fill = ((Polygon)((Canvas)polygonDrawing).Children[0]).Fill;
                        //((Polygon)(((Canvas)(canvasMap.Children[i])).Children[0])).Stroke = ((Polygon)((Canvas)polygonDrawing).Children[0]).Stroke;
                        //((Polygon)(((Canvas)(canvasMap.Children[i])).Children[0])).StrokeThickness = ((Polygon)((Canvas)polygonDrawing).Children[0]).StrokeThickness;
                        //canvasMap.Children[i] = c;
                        break;
                    }
                }
                polygonDrawing = null;
            }
        }
        private void Ellipse_Checked(object sender, RoutedEventArgs e)
        {
            switch (checkedType)
            {
                case "polygon":
                    polygon.IsChecked = false;
                    break;
                case "text":
                    text.IsChecked = false;
                    break;
            }
            checkedType = "ellipse";
        }
        private void Polygon_Checked(object sender, RoutedEventArgs e)
        {
            switch (checkedType)
            {
                case "ellipse":
                    ellipse.IsChecked = false;
                    break;
                case "text":
                    text.IsChecked = false;
                    break;
            }
            checkedType = "polygon";
        }
        private void Text_Checked(object sender, RoutedEventArgs e)
        {
            switch (checkedType)
            {
                case "polygon":
                    polygon.IsChecked = false;
                    break;
                case "ellipse":
                    ellipse.IsChecked = false;
                    break;
            }
            checkedType = "text";
        }
        private void Ellipse_Unchecked(object sender, RoutedEventArgs e)
        {
            checkedType = "";
        }
        private void Polygon_Unchecked(object sender, RoutedEventArgs e)
        {
            checkedType = "";
        }
        private void Text_Unchecked(object sender, RoutedEventArgs e)
        {
            checkedType = "";
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            itemstoremove = new List<UIElement>();
            foreach (UIElement ui in canvasMap.Children)
            {
                if (ui.Uid.StartsWith("text") || ui.Uid.StartsWith("ellipse") || ui.Uid.StartsWith("polygon"))
                {
                    itemstoremove.Add(ui);
                }
            }
            foreach (UIElement ui in itemstoremove)
            {
                canvasMap.Children.Remove(ui);
            }
        }

        private void Redo_Click(object sender, RoutedEventArgs e)
        {
           if(!redo)
            {
                if (itemstoremove.Count != 0)
                {
                    foreach (UIElement uie in itemstoremove)
                    {
                        canvasMap.Children.Remove(uie);
                    }

                    itemstoremove = new List<UIElement>();
                }
                else if(undoedElement!=null)
                {
                    canvasMap.Children.Add(undoedElement);
                    undoedElement = null;
                }
                redo = true;
                undo = false;
            }
        }

        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            if(!undo)
            {
                if (itemstoremove.Count != 0)
                {
                    foreach (UIElement uie in itemstoremove)
                    {
                        canvasMap.Children.Add(uie);
                    }


                }
                else
                {
                    UIElement uie = canvasMap.Children[canvasMap.Children.Count - 1];
                    if (uie.Uid.StartsWith("text") || uie.Uid.StartsWith("ellipse") || uie.Uid.StartsWith("polygon"))
                    {
                        canvasMap.Children.Remove(uie);
                    }
                    undoedElement = uie;
                }
               // itemstoremove = new List<UIElement>();
                undo = true;
                redo = false;
            }
            
        }

        private void canvasMap_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            switch(checkedType)
            {
                case "ellipse":
                    Elipse ellipseWindow = new Elipse((System.Windows.Point)(e.GetPosition(canvasMap)),null);
                    ellipse.IsChecked = false;
                    ellipseWindow.ShowDialog();
                    if(ellipseDrawing!=null)
                    {
                        UIElement el = ellipseDrawing;
                        el.AddHandler(MouseLeftButtonDownEvent, new RoutedEventHandler(Edit_Ellipse));
                        canvasMap.Children.Add(el);
                        ellipseDrawing = null;
                        undo = false;
                        redo = true;
                    }
                    checkedType = "";
                    break;
                case "polygon":
                    System.Windows.Point p = (System.Windows.Point)(e.GetPosition(canvasMap));
                    polygonPoints.Add(p);
                    //PolygonW polygonWindow=new PolygonW((System.Windows.Point)(e.GetPosition(canvasMap)));
                    //polygon.IsChecked = false;
                    //polygonWindow.ShowDialog();
                    //if(polygonDrawing!=null)
                    //{
                    //    UIElement pol = polygonDrawing;
                    //    canvasMap.Children.Add(pol);
                    //    polygonDrawing = null;
                    //    undo = false;
                    //    redo = true;
                    //}
                    break;
                case "text":
                    Text textWindow = new Text((System.Windows.Point)(e.GetPosition(canvasMap)),null);
                    text.IsChecked = false;
                    textWindow.ShowDialog();
                    if(textDrawing!=null)
                    {
                        
                        UIElement l = textDrawing;
                        l.AddHandler(MouseLeftButtonDownEvent, new RoutedEventHandler(Edit_Text));
                        canvasMap.Children.Add(l);
                        textDrawing = null;
                        undo = false;
                        redo = true;

                    }
                    checkedType = "";
                    break;
            }
            
        }

        private void canvasMap_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(checkedType=="polygon" && polygonPoints.Count>=3)
            {
                PolygonW polygonWindow = new PolygonW((System.Windows.Point)(e.GetPosition(canvasMap)), null, polygonPoints);
                polygon.IsChecked = false;

                polygonWindow.ShowDialog();
                if (polygonDrawing != null)
                {

                    UIElement pol = polygonDrawing;
                    pol.AddHandler(MouseLeftButtonDownEvent, new RoutedEventHandler(Edit_Polygon));
                    canvasMap.Children.Add(pol);
                    polygonDrawing = null;
                    undo = false;
                    redo = true;
                }
                polygonPoints.Clear();
            }
        }

        private void Connections_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in lineEntities.Values)
            {
                if(powerEntities.ContainsKey(item.Item1.FirstEnd))
                    powerEntities[item.Item1.FirstEnd] = powerEntities[item.Item1.FirstEnd] + 1;
                if (powerEntities.ContainsKey(item.Item1.SecondEnd))
                    powerEntities[item.Item1.SecondEnd] = powerEntities[item.Item1.SecondEnd] + 1;
            }
            if (!connections)
            {
                foreach (var item in drawnEntities)
                {
                    if (powerEntities.ContainsKey(item.Key))
                    {
                        if (powerEntities[item.Key] < 3)
                        {
                                item.Value.Item2.Stroke = System.Windows.Media.Brushes.Salmon;
                                item.Value.Item2.Fill = System.Windows.Media.Brushes.Salmon;
                        }
                        else if (powerEntities[item.Key] >= 3 && powerEntities[item.Key] < 5)
                        {
                                item.Value.Item2.Stroke = System.Windows.Media.Brushes.Red;
                                item.Value.Item2.Fill = System.Windows.Media.Brushes.Red;
                            
                        }
                        else
                        {
                                item.Value.Item2.Stroke = System.Windows.Media.Brushes.DarkRed;
                                item.Value.Item2.Fill = System.Windows.Media.Brushes.DarkRed;
                            
                        }
                    }
                    else
                    {
                        item.Value.Item2.Stroke = System.Windows.Media.Brushes.Salmon;
                        item.Value.Item2.Fill = System.Windows.Media.Brushes.Salmon;
                    }
                    
                }
                connections = true;
            }
            else
            {
                if (colorClicked)
                {
                    coloringEntities();
                }
                else
                {


                    foreach (var item in drawnEntities.Values)
                    {
                        if (item.Item1 is SwitchEntity)
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Pink;
                            item.Item2.Fill = System.Windows.Media.Brushes.Pink;
                        }
                        else if (item.Item1 is SubstationEntity)
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Blue;
                            item.Item2.Fill = System.Windows.Media.Brushes.Blue;
                        }
                        else
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Green;
                            item.Item2.Fill = System.Windows.Media.Brushes.Green;
                        }
                    }
                }
                connections = false;
            }
        }

        private void Lines_Click(object sender, RoutedEventArgs e)
        {
            if (!lines)
            {
                foreach (var item in lineEntities.Values)
                {
                    if (item.Item1.IsUnderground)
                    {
                        item.Item2.Stroke = System.Windows.Media.Brushes.Black;
                    }
                    else
                    {
                        if (item.Item1.ConductorMaterial.Equals("Acsr"))
                            item.Item2.Stroke = System.Windows.Media.Brushes.YellowGreen;
                        else if (item.Item1.ConductorMaterial.Equals("Steel"))
                            item.Item2.Stroke = System.Windows.Media.Brushes.Orange;
                        else if (item.Item1.ConductorMaterial.Equals("Copper"))
                            item.Item2.Stroke = System.Windows.Media.Brushes.SandyBrown;
                        else
                            item.Item2.Stroke = System.Windows.Media.Brushes.Purple;
                    }
                }
                lines = true;
                resistance = false;
            }
            else
            {
                foreach (var item in lineEntities.Values)
                {
                    item.Item2.Stroke = System.Windows.Media.Brushes.Gray;
                }
                lines = false;
            }
        }

        private void Resistance_Click(object sender, RoutedEventArgs e)
        {
            if (!resistance)
            {
                foreach (var item in lineEntities.Values)
                {
                    if (item.Item1.R < 1)
                        item.Item2.Stroke = System.Windows.Media.Brushes.DarkRed;
                    else if (item.Item1.R >= 1 && item.Item1.R < 2)
                        item.Item2.Stroke = System.Windows.Media.Brushes.Orange;
                    else
                        item.Item2.Stroke = System.Windows.Media.Brushes.Yellow;
                }
                resistance = true;
                lines = false;
            }
            else
            {
                foreach (var item in lineEntities.Values)
                {
                    item.Item2.Stroke = System.Windows.Media.Brushes.Gray;
                }
                resistance = false;
            }
        }

        private void Switch_Click(object sender, RoutedEventArgs e)
        {
            if (!switchClicked)
            {
                foreach (var item in lineEntities.Values)
                {
                    if (drawnEntities.ContainsKey(item.Item1.FirstEnd))
                    {
                        if (drawnEntities[item.Item1.FirstEnd].Item1 is SwitchEntity)
                        {
                            SwitchEntity sw = (SwitchEntity)drawnEntities[item.Item1.FirstEnd].Item1;
                            if (sw.Status == "Open")
                            {
                                drawnEntities[item.Item1.FirstEnd].Item2.Stroke = System.Windows.Media.Brushes.Red;
                                drawnEntities[item.Item1.FirstEnd].Item2.Fill = System.Windows.Media.Brushes.Red;
                                item.Item2.Stroke = System.Windows.Media.Brushes.Red;
                            }
                            else
                            {
                                drawnEntities[item.Item1.FirstEnd].Item2.Stroke = System.Windows.Media.Brushes.Blue;
                                drawnEntities[item.Item1.FirstEnd].Item2.Fill = System.Windows.Media.Brushes.Blue;
                                item.Item2.Stroke = System.Windows.Media.Brushes.Blue;
                            }
                        }
                        else
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Transparent;
                            if (intersections.ContainsKey(item.Item1.Id))
                            {
                                foreach (var intersection in intersections[item.Item1.Id])
                                {
                                    intersection.Stroke = System.Windows.Media.Brushes.Transparent;
                                    intersection.Fill = System.Windows.Media.Brushes.Transparent;
                                }
                            }
                        }
                    }
                }

                foreach (var item in drawnEntities.Values)
                {
                    if (item.Item1 is SwitchEntity)
                    {
                        SwitchEntity sw = (SwitchEntity)item.Item1;
                        if (sw.Status == "Open")
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Red;
                            item.Item2.Fill = System.Windows.Media.Brushes.Red;
                        }
                        else
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Blue;
                            item.Item2.Fill = System.Windows.Media.Brushes.Blue;
                        }
                    }
                    else
                    {
                        item.Item2.Stroke = System.Windows.Media.Brushes.Transparent;
                        item.Item2.Fill = System.Windows.Media.Brushes.Transparent;
                    }
                }
                switchClicked = true;
            }
            else
            {
                if (colorClicked)
                {
                    coloringEntities();
                }
                else
                {
                    foreach (var item in drawnEntities.Values)
                    {
                        if (item.Item1 is SwitchEntity)
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Pink;
                            item.Item2.Fill = System.Windows.Media.Brushes.Pink;
                        }
                        else if (item.Item1 is SubstationEntity)
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Blue;
                            item.Item2.Fill = System.Windows.Media.Brushes.Blue;
                        }
                        else
                        {
                            item.Item2.Stroke = System.Windows.Media.Brushes.Green;
                            item.Item2.Fill = System.Windows.Media.Brushes.Green;
                        }
                    }
                }
                foreach (var item in lineEntities.Values)
                {
                    item.Item2.Stroke = System.Windows.Media.Brushes.Gray;
                    if (intersections.ContainsKey(item.Item1.Id))
                    {
                        foreach (var intersection in intersections[item.Item1.Id])
                        {
                            intersection.Stroke = System.Windows.Media.Brushes.Purple;
                            intersection.Fill = System.Windows.Media.Brushes.Transparent;
                        }
                    }
                }
                switchClicked = false;
            }
        }

        private void Color_Click(object sender, RoutedEventArgs e)
        {
            ColorChange colorWindow = new ColorChange();
            colorWindow.ShowDialog();

            if (modelLoaded && toChangeColor)
            {
                coloringEntities();
                toChangeColor = false;
            }
        }

        private void coloringEntities()
        {
            colorClicked = true;
            foreach (var item in drawnEntities.Values)
            {
                if (item.Item1 is SwitchEntity)
                {
                    if (switchC)
                    {
                        var converter = new System.Windows.Media.BrushConverter();
                        var brush = (System.Windows.Media.Brush)converter.ConvertFromString(switchCol.ToString());

                        item.Item2.Fill = brush;
                        item.Item2.StrokeThickness = 0;
                    }
                    else if (!switchPic.Equals(""))
                    {
                        BitmapImage theImageNode = new BitmapImage(new Uri(switchPic));
                        ImageBrush myImageBrush = new ImageBrush(theImageNode);
                        item.Item2.Fill = myImageBrush;
                        item.Item2.StrokeThickness = 0;

                    }
                    else
                    {
                        item.Item2.Stroke = System.Windows.Media.Brushes.Pink;
                        item.Item2.Fill = System.Windows.Media.Brushes.Pink;
                    }

                }
                else if (item.Item1 is SubstationEntity)
                {
                    if (subC)
                    {
                        var converter = new System.Windows.Media.BrushConverter();
                        var brush = (System.Windows.Media.Brush)converter.ConvertFromString(subCol.ToString());

                        item.Item2.Fill = brush;
                        item.Item2.StrokeThickness = 0;
                    }
                    else if (!subPic.Equals(""))
                    {
                        BitmapImage theImageNode = new BitmapImage(new Uri(subPic));
                        ImageBrush myImageBrush = new ImageBrush(theImageNode);
                        item.Item2.Fill = myImageBrush;
                        item.Item2.StrokeThickness = 0;

                    }
                    else
                    {
                        item.Item2.Stroke = System.Windows.Media.Brushes.Blue;
                        item.Item2.Fill = System.Windows.Media.Brushes.Blue;
                    }
                }
                else
                {
                    if (nodeC)
                    {
                        var converter = new System.Windows.Media.BrushConverter();
                        var brush = (System.Windows.Media.Brush)converter.ConvertFromString(nodeCol.ToString());

                        item.Item2.Fill = brush;
                        item.Item2.StrokeThickness = 0;
                    }
                    else if (!nodePic.Equals(""))
                    {
                        BitmapImage theImageNode = new BitmapImage(new Uri(nodePic));
                        ImageBrush myImageBrush = new ImageBrush(theImageNode);
                        item.Item2.Fill = myImageBrush;
                        item.Item2.StrokeThickness = 0;

                    }
                    else
                    {
                        item.Item2.Stroke = System.Windows.Media.Brushes.Green;
                        item.Item2.Fill = System.Windows.Media.Brushes.Green;
                    }
                }
            }
        }

        private void Animation_Click(object sender, RoutedEventArgs e)
        {
            AnimationWindow animationWindow = new AnimationWindow();
            animationWindow.ShowDialog();
        }

        private void Screenshot_Click(object sender, RoutedEventArgs e)
        {
            var target = this;
            string fileName = "..//Debug/screenshot" + DateTime.Now.ToString("yyyy_MM_ddTHH_mm_ss") + ".jpg";
            if (target == null || string.IsNullOrEmpty(fileName))
            {
                return;
            }

            Rect bounds = VisualTreeHelper.GetDescendantBounds(target);

            RenderTargetBitmap renderTarget = new RenderTargetBitmap((Int32)bounds.Width, (Int32)bounds.Height, 96, 96, PixelFormats.Pbgra32);

            DrawingVisual visual = new DrawingVisual();

            using (DrawingContext context = visual.RenderOpen())
            {
                VisualBrush visualBrush = new VisualBrush(target);
                context.DrawRectangle(visualBrush, null, new Rect(new System.Windows.Point(), bounds.Size));
            }

            renderTarget.Render(visual);
            PngBitmapEncoder bitmapEncoder = new PngBitmapEncoder();
            bitmapEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            using (Stream stm = File.Create(fileName))
            {
                bitmapEncoder.Save(stm);
            }
            
        }

        //From UTM to Latitude and longitude in decimal

        public static void ToLatLon(double utmX, double utmY, int zoneUTM, out double latitude, out double longitude)
		{
			bool isNorthHemisphere = true;

			var diflat = -0.00066286966871111111111111111111111111;
			var diflon = -0.0003868060578;

			var zone = zoneUTM;
			var c_sa = 6378137.000000;
			var c_sb = 6356752.314245;
			var e2 = Math.Pow((Math.Pow(c_sa, 2) - Math.Pow(c_sb, 2)), 0.5) / c_sb;
			var e2cuadrada = Math.Pow(e2, 2);
			var c = Math.Pow(c_sa, 2) / c_sb;
			var x = utmX - 500000;
			var y = isNorthHemisphere ? utmY : utmY - 10000000;

			var s = ((zone * 6.0) - 183.0);
			var lat = y / (c_sa * 0.9996);
			var v = (c / Math.Pow(1 + (e2cuadrada * Math.Pow(Math.Cos(lat), 2)), 0.5)) * 0.9996;
			var a = x / v;
			var a1 = Math.Sin(2 * lat);
			var a2 = a1 * Math.Pow((Math.Cos(lat)), 2);
			var j2 = lat + (a1 / 2.0);
			var j4 = ((3 * j2) + a2) / 4.0;
			var j6 = ((5 * j4) + Math.Pow(a2 * (Math.Cos(lat)), 2)) / 3.0;
			var alfa = (3.0 / 4.0) * e2cuadrada;
			var beta = (5.0 / 3.0) * Math.Pow(alfa, 2);
			var gama = (35.0 / 27.0) * Math.Pow(alfa, 3);
			var bm = 0.9996 * c * (lat - alfa * j2 + beta * j4 - gama * j6);
			var b = (y - bm) / v;
			var epsi = ((e2cuadrada * Math.Pow(a, 2)) / 2.0) * Math.Pow((Math.Cos(lat)), 2);
			var eps = a * (1 - (epsi / 3.0));
			var nab = (b * (1 - epsi)) + lat;
			var senoheps = (Math.Exp(eps) - Math.Exp(-eps)) / 2.0;
			var delt = Math.Atan(senoheps / (Math.Cos(nab)));
			var tao = Math.Atan(Math.Cos(delt) * Math.Tan(nab));

			longitude = ((delt * (180.0 / Math.PI)) + s) + diflon;
			latitude = ((lat + (1 + e2cuadrada * Math.Pow(Math.Cos(lat), 2) - (3.0 / 2.0) * e2cuadrada * Math.Sin(lat) * Math.Cos(lat) * (tao - lat)) * (tao - lat)) * (180.0 / Math.PI)) + diflat;
		}
	}
}
