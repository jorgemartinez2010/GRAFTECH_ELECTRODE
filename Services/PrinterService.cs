using GRAFTECH.Models;
using GRAFTECH.Models.req;
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GRAFTECH.Services
{
    public class PrinterService
    {
        private readonly SqlService _sqlService;
        private readonly GenerateZpl _generateZpl;
        public PrinterService(SqlService sqlService, GenerateZpl generateZpl)
        {
            _sqlService = sqlService;
            _generateZpl = generateZpl;
        }
        public async Task<bool> SendToPrint(string ip, int port, string data)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    client.SendTimeout = 1000;
                    await client.ConnectAsync(ip, port);
                    using (var stream = client.GetStream())
                    {
                        byte[] buffer = Encoding.UTF8.GetBytes(data);
                        await stream.WriteAsync(buffer, 0, buffer.Length);
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<Result<bool>> PrintElectrode(string FO_Number, string BosNumber, string Language_Code)
        {
            try
            {
                var result = _sqlService.GetDataToPrintElectrode(FO_Number, BosNumber);
                if (!result.IsSuccess) return Result<bool>.Failure(result.Message);

                var ipPrinter = _sqlService.GetIpToPrint("Electrode");

                var labels = _generateZpl.CreateLabelFieldsElectrode(result.Data, Language_Code);
                var zpl = _generateZpl.ApplyReplacements(zplElectrode, labels);

                var IsPrinted = await SendToPrint(ipPrinter, 9100, zpl);

                return Result<bool>.Success(IsPrinted);
            }
            catch (Exception)
            {
                return Result<bool>.Failure("Ocurrió un error al intentar imprimir el pallet.");
            }
        }
        public async Task<Result<bool>> PrintPallet(int Order_ID, int Pallet_Number, string Language_Code)
        {
            try
            {
                var result = _sqlService.GetDataToPrintPallet(Order_ID, Pallet_Number);
                if (!result.IsSuccess) return Result<bool>.Failure(result.Message);

                var ipPrinter = _sqlService.GetIpToPrint("Pallet");

                var labels = _generateZpl.CreateLabelFieldsPallet(result.Data, Language_Code);
                
                var zpl = _generateZpl.ApplyReplacements(zplPallet, labels);

                var IsPrinted = await SendToPrint(ipPrinter, 9100, zpl);

                return Result<bool>.Success(IsPrinted);
            }
            catch (Exception)
            {
                return Result<bool>.Failure("Ocurrió un error al intentar imprimir el pallet.");
            }
        }

        private readonly string zplElectrode = @"^XA
            ^CI28
            ^PW800
            ^LL550

            ^FT300,180^BQN,2,5^FDHM,{CodeQR}^FS

            ^FO30,30
            ^A0N,30,30
            ^FDTAMAÑO ELEC.^FS

            ^FO450,30
            ^A0N,30,30
            ^FD{ELECTRODE_SIZE_MM} mm^FS

            ^FO450,70
            ^A0N,28,28
            ^FD{ELECTRODE_SIZE_INCHES} in^FS

            ^FO30,80
            ^A0N,30,30
            ^FDSpld^FS

            ^FO30,120
            ^A0N,30,30
            ^FDNUMERO BOS^FS

            ^FO450,120
            ^A0N,45,45
            ^FD{BOS_NUMBER}^FS

            ^FO30,170
            ^A0N,30,30
            ^FDTAMAÑO SOCKET^FS

            ^FO300,170
            ^A0N,30,30
            ^FD{IECNumber}^FS

            ^FO30,210
            ^A0N,30,30
            ^FDLONG. ELEC.^FS

            ^FO300,210
            ^A0N,30,30
            ^FD{ELECTRODE_LENGTH_MM} mm^FS

            ^FO450,210
            ^A0N,30,30
            ^FD{ELECTRODE_LENGTH_INCHES} in^FS

            ^FO30,250
            ^A0N,30,30
            ^FDPESO ELEC.^FS

            ^FO300,250
            ^A0N,30,30
            ^FD{ELECTRODE_WEIGHT_KG} kg^FS

            ^FO450,250
            ^A0N,30,30
            ^FD{ELECTRODE_WEIGHT_POUNDS} lb^FS

            ^FO30,290
            ^A0N,30,30
            ^FDPESO NIPLE^FS

            ^FO300,290
            ^A0N,30,30
            ^FD{PIN_WEIGHT_KG} kg^FS

            ^FO450,290
            ^A0N,30,30
            ^FD{PIN_WEIGHT_POUNDS} lb^FS

            ^FO30,330
            ^A0N,30,30
            ^FDPESO TOTAL^FS

            ^FO300,330
            ^A0N,30,30
            ^FD{NET_WEIGHT_KG} kg^FS

            ^FO450,330
            ^A0N,30,30
            ^FD{NET_WEIGHT_POUNDS} lb^FS

            ^FO30,390
            ^BY3,3,80
            ^BCN,80,Y,N,N
            ^FD{CodeBr}^FS


            ^XZ
            ";
        private readonly string zplPallet = @"
                ^XA
                ^CI28
                ^PW800
                ^LL1000
                
                ^CF0,30,30
                
                ^FO30,30^A0N,40,40^FD{PLABEL_lblOrderType}^FS
                
                ^FO30,90^FD{PLABEL_lblTo}:^FS
                ^FO200,90^FD{Long_Name}^FS
                
                ^FO200,120^A0N,25,25^FD{ADDRESS_1}^FS
                ^FO200,150^A0N,25,25^FD{ADDRESS_2}^FS
                ^FO200,180^A0N,25,25^FD{ADDRESS_3}^FS
                ^FO200,210^A0N,25,25^FD{ADDRESS_4}^FS
                
                ^FO30,250^FD{PLABEL_Label7}:^FS
                ^FO300,250^FD{ORDER_NUMBER}^FS
                
                ^FO30,290^FD{PLABEL_lblOrder}:^FS
                ^FO300,290^FD{CUSTOMER_ORDER_NUMBER}^FS
                
                ^FO30,330^FD{PLABEL_lblDimensions}:^FS
                ^FO300,330^FD{DIAMETER_MM} x {LENGTH_MM} mm^FS
                
                ^FO30,370^FD{PLABEL_lblGrade}:^FS
                ^FO300,370^FD{GRADE} / {Grade2}^FS
                
                ^FO30,410^FD{PLABEL_lblNet}:^FS
                ^FO300,410^FD{NET_WEIGHT} kg^FS
                
                ^FO30,450^FD{PLABEL_Label1}:^FS
                ^FO300,450^FD{NET_WEIGHT_LB} lb^FS
                
                ^FO30,490^FD{PLABEL_lblGross}:^FS
                ^FO300,490^FD{GROSS_WEIGHT} kg^FS
                
                ^FO30,530^FD{PLABEL_Label2}:^FS
                ^FO300,530^FD{GROSS_WEIGHT_LB} lb^FS
                
                ^FO30,570^FD{PLABEL_lblPieces}:^FS
                ^FO300,570^FD{PIECE_COUNT}^FS
                
                ^FO30,610^FD{PLABEL_lblPallet}:^FS
                ^FO300,610^FD{PALLET_NUMBER} {PLABEL_lblOf} {PALLET_COUNT}^FS
                
                ^FO30,650^FD{PLABEL_Label3}:^FS
                ^FO300,650^FD{SHIP_DATE}^FS
                
                ^FO30,690^FD{PLABEL_Label8}:^FS
                ^FO200,690^A0N,25,25^FD{ADDITIONAL_INFO}^FS
                
                ^FO30,730^FD{PLABEL_lblMadeIn}:^FS
                ^FO300,730^FD{COMPANY_NAME}^FS
                
                ^FO30,760^A0N,25,25^FD{COMPANY_ADDRESS}^FS
                
                ^BY3,3,120
                ^FO150,820
                ^BCN,120,Y,N,N
                ^FD{CodeBr}^FS
                
                ^XZ
            ";
    }
}
