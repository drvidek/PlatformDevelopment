using System.Collections.Generic;
using UnityEngine;

namespace Bejeweled
{
    public class JewelGrid : GameGrid<Jewel>
    {
        private List<Jewel> jewelsScoredInRow = new();
        private List<Jewel> allJewelsScored = new();

        public const int comboMin = 3;
        protected override void OnGridContentsChanging(Vector3Int coord)
        {
            // Move the piece in the new location to the old location //

            // Get the piece which is being displaced at the new cell
            Jewel displacedPiece = GetPieceAtCoord(coord);

            if (!displacedPiece)
                return;

            // Move it physically to the old cell
            SnapToCoordCentre(displacedPiece.transform, coordPickup);

            // Assign the piece to the old cell
            AssignPieceToCoord(displacedPiece, coordPickup);

            AssignPieceToCoord(null, coord);

            // Check neighbours at that cell
            CheckNeighbours(coordPickup);
        }

        protected override void OnGridContentsChanged(Vector3Int coord)
        {
            // Check the new location for neighbours
            CheckNeighbours(coord);
        }

        private void CheckNeighbours(Vector3Int coordStart)
        {
            allJewelsScored.Clear();

            Jewel jewelStart = GetPieceAtCoord(coordStart);

            jewelsScoredInRow.Clear();

            CheckNeighbour(coordStart, Vector3Int.right);
            CheckNeighbour(coordStart, Vector3Int.left);

            if (jewelsScoredInRow.Count >= comboMin - 1)
            {
                print($"Match {jewelsScoredInRow.Count + 1} horizontal");
                allJewelsScored.AddRange(jewelsScoredInRow);
            }

            jewelsScoredInRow.Clear();

            CheckNeighbour(coordStart, Vector3Int.up);
            CheckNeighbour(coordStart, Vector3Int.down);

            if (jewelsScoredInRow.Count >= comboMin - 1)
            {
                print($"Match {jewelsScoredInRow.Count + 1} vertical");
                allJewelsScored.AddRange(jewelsScoredInRow);
            }

            allJewelsScored.Add(jewelStart);

            if (allJewelsScored.Count < comboMin)
                return;

            foreach (Jewel jewel in allJewelsScored)
            {
                print("Destroying " + jewel.shape);
                Destroy(jewel.gameObject);
            }
        }

        private void CheckNeighbour(Vector3Int coordStart, Vector3Int direction)
        {
            // Calculate the neighbour coordinate
            Vector3Int coordCheck = coordStart + direction;

            // If the neighbour is not valid, stop
            if (!ValidCoord(coordCheck))
            {
                return;
            }

            // Get both pieces
            Jewel jewelA = GetPieceAtCoord(coordStart);
            Jewel jewelB = GetPieceAtCoord(coordCheck);

            // If they match...
            if (Jewel.Match(jewelA, jewelB))
            {
                // Add the new piece to the scoring list
                jewelsScoredInRow.Add(jewelB);

                // Check that piece's neighbour in the same direction
                CheckNeighbour(coordCheck, direction);
            }
        }

    }
}