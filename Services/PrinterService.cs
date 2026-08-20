using GRAFTECH.Models;
using GRAFTECH.Models.req;
using Serilog;
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GRAFTECH.Services
{
    public class PrinterService
    {
        private readonly SqlService _sqlService;
        public PrinterService(SqlService sqlService)
        {
            _sqlService = sqlService;
        }
        public async Task<bool> SendToPrint(string ip, int port, string data)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    client.SendTimeout = 5000;
                    await client.ConnectAsync(ip, port);
                    using (var stream = client.GetStream())
                    {
                        byte[] buffer = Encoding.UTF8.GetBytes(data);
                        await stream.WriteAsync(buffer, 0, buffer.Length);
                    }
                }
                return true;
            }
            catch (TimeoutException te)
            {
                Log.Error(
                    te,
                    "Error de tiempo de espera al enviar a imprimir. Error en metodo SendToPrint() con parametros IP={IP}, Port={Port}, Data={Data}",
                    ip,
                    port,
                    data);
                return false;
            }
            catch (SocketException se)
            {
                Log.Error(
                    se,
                    "Error de socket al enviar a imprimir. Error en metodo SendToPrint() con parametros IP={IP}, Port={Port}, Data={Data}",
                    ip,
                    port,
                    data);
                return false;
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Error inesperado al enviar a imprimir. Error en metodo SendToPrint() con parametros IP={IP}, Port={Port}, Data={Data}",
                    ip,
                    port,
                    data);
                return false;
            }
        }
        public async Task<Result<bool>> PrintElectrode(string FO_Number, string BosNumber, string Language)
        {
            try
            {
                var result = _sqlService.GetDataToPrintElectrode(FO_Number, BosNumber, Language);
                if (!result.IsSuccess) return Result<bool>.Failure(result.Message);

                if (string.IsNullOrWhiteSpace(result.Data.LabelCode))
                    return Result<bool>.Failure("No se encontró el código de etiqueta para imprimir.");

                if (string.IsNullOrWhiteSpace(result.Data.PrinterIpAddress) || string.IsNullOrWhiteSpace(result.Data.PrinterPort))
                    return Result<bool>.Failure("No se encontró la información de la impresora para imprimir.");

                var IsPrinted = await SendToPrint(result.Data.PrinterIpAddress, Convert.ToInt32(result.Data.PrinterPort), result.Data.LabelCode);

                if (!IsPrinted)
                    return Result<bool>.Failure("No fue posible imprimir la etiqueta. Consulte el log para obtener más detalles.");

                return Result<bool>.Success(IsPrinted);
            }
            catch (Exception ex)
            {

                Log.Error(
                    ex,
                    "Error inesperado al intentar imprimir el pallet. Método: PrintPallet(). Parámetros: FO_Number={FO_Number}, BosNumber={BosNumber}, Language={Language}",
                    FO_Number,
                    BosNumber,
                    Language);
                return Result<bool>.Failure("Ocurrió un error al intentar imprimir el electrodo.");
            }
        }
        public async Task<Result<bool>> PrintPallet(int Order_ID, int Pallet_Number, string Language)
        {
            try
            {
                var result = _sqlService.GetDataToPrintPallet(Order_ID, Pallet_Number, Language);
                if (!result.IsSuccess) return Result<bool>.Failure(result.Message);

                if (string.IsNullOrWhiteSpace(result.Data.LabelCode))
                    return Result<bool>.Failure("No se encontró el código de etiqueta para imprimir.");

                if (string.IsNullOrWhiteSpace(result.Data.PrinterIpAddress) || string.IsNullOrWhiteSpace(result.Data.PrinterPort))
                    return Result<bool>.Failure("No se encontró la información de la impresora para imprimir.");

                var IsPrinted = await SendToPrint(result.Data.PrinterIpAddress, Convert.ToInt32(result.Data.PrinterPort), result.Data.LabelCode);

                if (!IsPrinted)
                    return Result<bool>.Failure("No fue posible imprimir la etiqueta. Consulte el log para obtener más detalles.");

                return Result<bool>.Success(IsPrinted);
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Error inesperado al intentar imprimir el pallet. Método: PrintPallet(). Parámetros: Order_ID={Order_ID}, Pallet_Number={Pallet_Number}, Language={Language}",
                    Order_ID,
                    Pallet_Number,
                    Language);
                return Result<bool>.Failure("Ocurrió un error al intentar imprimir el pallet.");
            }
        }
    }
}
