using System.Runtime.InteropServices;

namespace SkyLand;

internal record AntivirusInfo(string Name, string State, string Signatures);

internal static class AntivirusService
{
    // Windows Security Center: consulta local dos produtos registrados.
    public static List<AntivirusInfo> Read()
    {
        var list = (IProductList)Activator.CreateInstance(Type.GetTypeFromCLSID(
            new Guid("17072F7B-9ABE-4A74-A261-1EB76B55107A"), throwOnError: true));
        try
        {
            list.Initialize(4); // WSC_SECURITY_PROVIDER_ANTIVIRUS
            var result = new List<AntivirusInfo>();
            var count = list.Count();
            for (uint i = 0; i < count; i++)
            {
                var product = list.Item(i);
                try
                {
                    var name = product.Name();
                    string state;
                    string signatures;
                    try { state = product.State() switch { 0 => "Ativado", 1 => "Desativado", 2 => "Proteção pausada", 3 => "Licença expirada", _ => "Estado não informado" }; }
                    catch (COMException) { state = "Não foi possível consultar a proteção"; }
                    try { signatures = product.Signatures() == 1 ? "Definições atualizadas" : "Definições desatualizadas"; }
                    catch (COMException) { signatures = "Atualização das definições não informada"; }
                    result.Add(new AntivirusInfo(name, state, signatures));
                }
                finally { Marshal.ReleaseComObject(product); }
            }
            return result;
        }
        finally { Marshal.ReleaseComObject(list); }
    }

    [ComImport, Guid("722A338C-6E8E-4E72-AC27-1417FB0C81C2"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface IProductList
    {
        void Initialize(uint provider);
        int Count();
        [return: MarshalAs(UnmanagedType.Interface)] IProduct Item(uint index);
    }

    [ComImport, Guid("8C38232E-3A45-4A27-92B0-1A16A975F669"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface IProduct
    {
        [return: MarshalAs(UnmanagedType.BStr)] string Name();
        int State();
        int Signatures();
    }
}
