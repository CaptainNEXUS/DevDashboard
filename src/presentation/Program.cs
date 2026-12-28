using Application;
using Domain;
using Infrastructure;
using Presentation;

// Everything read and saved sits next to the application, whatever folder it is started from.
string applicationFolder = AppContext.BaseDirectory;
MessageBoard board = new();
SavedState savedState = new(new ApplicationFolder(applicationFolder), board);
savedState.CheckWritable();

StyleFolder styleFolder = new(Path.Combine(applicationFolder, "styles"));
StyleSelector styleSelector = new(new StyleSelection(styleFolder, savedState, board, StyleSheet.ColorNames));
WelcomePanel panel = new(new CountClick(new ClickCounter()), styleSelector, board);

new MainWindow(panel, styleSelector, new PanelLayout(savedState)).Run();
