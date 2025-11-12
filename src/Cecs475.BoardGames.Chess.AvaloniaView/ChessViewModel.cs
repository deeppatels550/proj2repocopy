using Cecs475.BoardGames;
using Cecs475.BoardGames.Chess.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Cecs475.BoardGames.Chess.AvaloniaView
{

	// Represents a single square on the chessboard.
	public class ChessSquare : INotifyPropertyChanged
	{
		private ChessPiece mPiece;
		private bool mIsSelected;
		private bool mIsHovered;

		public int Row { get; }
		public int Col { get; }

		public ChessPiece Piece
		{
			get => mPiece;
			set
			{
				if (!mPiece.Equals(value))
				{
					mPiece = value;
					OnPropertyChanged();
				}
			}
		}

		public bool IsSelected
		{
			get => mIsSelected;
			set
			{
				if (mIsSelected != value)
				{
					mIsSelected = value;
					OnPropertyChanged();
				}
			}
		}

		public bool IsHovered
		{
			get => mIsHovered;
			set
			{
				if (mIsHovered != value)
				{
					mIsHovered = value;
					OnPropertyChanged();
				}
			}
		}

		public ChessSquare(int row, int col, ChessPiece piece)
		{
			Row = row;
			Col = col;
			mPiece = piece;
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		private void OnPropertyChanged([CallerMemberName] string? name = null)
			=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}


	public class ChessViewModel : INotifyPropertyChanged
	{
		private readonly ChessBoard mBoard = new ChessBoard();
		private ChessSquare? mSelectedSquare;

		public ObservableCollection<ChessSquare> Squares { get; }

		public event PropertyChangedEventHandler? PropertyChanged;
		public event EventHandler? GameFinished;

		public ChessViewModel()
		{
			Squares = new ObservableCollection<ChessSquare>(
				from pos in BoardPosition.GetRectangularPositions(8, 8)
				select new ChessSquare(pos.Row, pos.Column, mBoard.GetPieceAtPosition(pos))
			);
		}

		public int CurrentPlayer => mBoard.CurrentPlayer;
		public bool CanUndo => mBoard.MoveHistory.Any();
		public GameAdvantage BoardAdvantage => mBoard.CurrentAdvantage;

		// 🔹 Handle click selection logic
		public void SelectSquare(ChessSquare square)
		{

			if (mSelectedSquare == square)
			{
				square.IsSelected = false;
				mSelectedSquare = null;
				return;
			}


			if (mSelectedSquare == null)
			{
				if (square.Piece.Player == mBoard.CurrentPlayer &&
					square.Piece.PieceType != ChessPieceType.Empty)
				{
					square.IsSelected = true;
					mSelectedSquare = square;
				}
			}
			else
			{

				var move = new ChessMove(
					new BoardPosition(mSelectedSquare.Row, mSelectedSquare.Col),
					new BoardPosition(square.Row, square.Col)
				);

				var legalMoves = mBoard.GetPossibleMoves()
					.Where(m => m.StartPosition.Equals(move.StartPosition) &&
								m.EndPosition.Equals(move.EndPosition));

				if (legalMoves.Any())
				{
					mBoard.ApplyMove(legalMoves.First());
					UpdateSquares();
					OnPropertyChanged(nameof(BoardAdvantage));
					OnPropertyChanged(nameof(CurrentPlayer));
					OnPropertyChanged(nameof(CanUndo));

					if (mBoard.IsFinished)
						GameFinished?.Invoke(this, EventArgs.Empty);
				}


				mSelectedSquare.IsSelected = false;
				mSelectedSquare = null;
			}
		}

		public void ApplyMove(ChessMove move)
		{
			mBoard.ApplyMove(move);
			UpdateSquares();
			OnPropertyChanged(nameof(BoardAdvantage));
			OnPropertyChanged(nameof(CurrentPlayer));
			OnPropertyChanged(nameof(CanUndo));

			if (mBoard.IsFinished)
				GameFinished?.Invoke(this, EventArgs.Empty);
		}

		public void UndoMove()
		{
			if (CanUndo)
			{
				mBoard.UndoLastMove();
				UpdateSquares();
				OnPropertyChanged(nameof(BoardAdvantage));
				OnPropertyChanged(nameof(CurrentPlayer));
				OnPropertyChanged(nameof(CanUndo));
			}
		}

		private void UpdateSquares()
		{
			foreach (var sq in Squares)
			{
				sq.Piece = mBoard.GetPieceAtPosition(new BoardPosition(sq.Row, sq.Col));
				sq.IsSelected = false;
				sq.IsHovered = false;
			}
		}

		private void OnPropertyChanged([CallerMemberName] string? name = null)
			=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
