using JRB.ConsoleUtilities;
using JRB.DisplayTable;

namespace TestConsole
{
    internal class Program
    {

        static void Main(string[] args)
        {
            using (ColorCodedConsoleOut colorCodedConsoleOut = new ColorCodedConsoleOut(keepWordsOnSameLine: true))
            {
                Console.SetOut(colorCodedConsoleOut);
                try
                {
                    DisplayTable displayTable = CreateDisplayTable();
                    displayTable.Display();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(new ErrorMessage(ex.ToString()));
                }
            }
            Console.ResetColor();
        }

        static DisplayTable CreateDisplayTable()
        {
            List<Planet> planets = GetPlanets().ToList();
            DistanceGrabber grabber = new DistanceGrabber();

            DisplayTable displayTable = new DisplayTable();

            TableColumn emptyHeaderColumn = new TableColumn(new BlankCell());
            emptyHeaderColumn.HeaderCellAlignment = CellAlignmentEnum.Center;
            emptyHeaderColumn.DataCellAlignment = CellAlignmentEnum.Left;
            displayTable.AddColumn(emptyHeaderColumn);

            planets.ForEach(p => displayTable.AddColumn(new TableColumn(p, new CellPadding(), CellAlignmentEnum.Left, new CellPadding(), CellAlignmentEnum.Right)));

            foreach (Planet planet in planets)
            {
                List<IColorCodedItem> rowItems = GetRowValues(planets, planet, grabber).ToList();
                displayTable.AddRowItems(rowItems);
            }

            displayTable.BorderSettings.ShowOutsideHorizontalBorder = true;
            displayTable.BorderSettings.ShowOutsideVerticalBorder = true;
            return displayTable;
        }

        static IEnumerable<Planet> GetPlanets()
        {
            yield return new Planet("Mercury");
            yield return new Planet("Venus");
            yield return new Planet("Earth");
            yield return new Planet("Mars");
            yield return new Planet("Jupiter");
            yield return new Planet("Saturn");
            yield return new Planet("Uranus");
            yield return new Planet("Neptune");
        }

        static IEnumerable<IColorCodedItem> GetRowValues(List<Planet> planets, Planet currentPlanet, DistanceGrabber grabber)
        {
            yield return currentPlanet;

            foreach (Planet p in planets)
            {
                if (currentPlanet.Name == p.Name)
                {
                    yield return new BlankCell();
                }
                else
                {
                    yield return new PlanetaryDistance(currentPlanet, p, grabber.GetNext());
                }
            }
        }

    }
}
