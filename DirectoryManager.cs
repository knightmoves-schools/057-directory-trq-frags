namespace knightmoves;

public class DirectoryManager{

    public void Create(string directoryName){
        Directory.CreateDirectory(Path.Combine(directoryName, "test-directory"));
    }
}