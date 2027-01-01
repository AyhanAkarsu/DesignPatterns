// Yüzeysel ve derin kopyalama arasındaki farkı gösterir.
using PrototypePattern.Concreta;

List<string> shallowCopyList = ["try", "try2"];

DocumentShallow documentShallow1 = new("try", "Shallow Copy", shallowCopyList);

DocumentShallow documentShallow2 = (DocumentShallow)documentShallow1.Clone();

shallowCopyList[0] = "try1";

Console.WriteLine("ShallowCopy");
Console.WriteLine("documentShallow1 Authors List[0]: " + documentShallow1.Authors[0]);
Console.WriteLine("documentShallow2 Authors List[0]: " + documentShallow2.Authors[0]);

Console.WriteLine("----------------");

List<string> deepCopyList = ["try", "try2"];

DocumentDeep documentDeep1 = new("try", "Deep Copy", deepCopyList);

DocumentDeep documentDeep2 = (DocumentDeep)documentDeep1.Clone();

deepCopyList[0] = "try0";
documentDeep1.Authors[0] = "try1";

Console.WriteLine("DeepCopy");
Console.WriteLine("deepCopyList List[0]: " +  deepCopyList[0]);
Console.WriteLine("documentDeep1 Authors List[0]: " + documentDeep1.Authors[0]);
Console.WriteLine("documentDeep2 Authors List[0]: " + documentDeep2.Authors[0]);



if (documentShallow2.Authors[0] != "try1" || documentDeep2.Authors[0] == documentDeep1.Authors[0])
    throw new Exception("Kopyalama davranışı hatalı.");
Console.WriteLine("Prototype: OK");
