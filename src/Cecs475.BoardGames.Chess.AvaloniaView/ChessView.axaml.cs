using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;

namespace Cecs475.BoardGames.Chess.AvaloniaView
{
	public partial class ChessView : UserControl
	{
		public ChessViewModel ChessViewModel { get; private set; }

		public ChessView()
		{
			InitializeComponent();
			ChessViewModel = DataContext as ChessViewModel ?? new ChessViewModel();
			DataContext = ChessViewModel;
		}

		private void OnSquareClick(object? sender, PointerPressedEventArgs e)
		{
			if (sender is Border border && border.DataContext is ChessSquare square && ChessViewModel != null)
			{
				ChessViewModel.SelectSquare(square);
			}
		}
	}
}
