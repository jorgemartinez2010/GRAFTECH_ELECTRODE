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
        ^PW600
        ^LH0,0
        ^FO5,5^GB535,390,2^FS
        ^FO5,55^GB535,2,2^FS
        ^FO5,150^GB535,2,2^FS
        ^FO5,200^GB535,2,2^FS
        ^FO5,295^GB535,2,2^FS
        ^FO5,175^GB535,2,2^FS
        ^FO5,250^GB535,2,2^FS
        ^FO5,225^GB535,2,2^FS
        ^FO5,345^GB535,2,2^FS
        ^FO270,150^GB2,145,2^FS
        ^FT290,40^A0N,22^FH\^FD{PLABEL_lblOrderType}^FS
        ^FT20,77^A0N,18^FH\^FD{PLABEL_lblTo}:^FS
        ^FT60,77^A0N,18^FH\^FD{Long_Name}^FS
        ^FT60,97^A0N,18^FH\^FD{ADDRESS_1}^FS
        ^FT60,117^A0N,18^FH\^FD{ADDRESS_2}^FS
        ^FT60,137^A0N,18^FH\^FD{ADDRESS_3}^FS
        ^FT10,169^A0N,15^FH\^FD{PLABEL_lblDimensions}^FS
        ^FO130,155^A0N,20^FB130,1,0,R^FH\^FD{DIAMETER_MM} x {LENGTH_MM}^FS
        ^FT280,169^A0N,15^FH\^FD{PLABEL_lblGrade}^FS
        ^FO380,155^A0N,20^FB150,1,0,R^FH\^FD{GRADE}^FS
        ^FT10,194^A0N,15^FH\^FD{PLABEL_lblNet} (KG)^FS
        ^FO130,180^A0N,20^FB130,1,0,R^FH\^FD{NET_WEIGHT}^FS
        ^FT10,220^A0N,15^FH\^FD{PLABEL_lblGross} (KG)^FS
        ^FO140,205^A0N,20^FB120,1,0,R^FH\^FD{GROSS_WEIGHT}^FS
        ^FT280,195^A0N,15^FH\^FD{PLABEL_lblNet} (LB)^FS
        ^FO400,180^A0N,20^FB130,1,0,R^FH\^FD{NET_WEIGHT_LB}^FS
        ^FT280,220^A0N,15^FH\^FD{PLABEL_lblGross} (LB)^FS
        ^FO420,205^A0N,20^FB110,1,0,R^FH\^FD{GROSS_WEIGHT_LB}^FS
        ^FT10,245^A0N,15^FH\^FDNO. OF PIECES^FS
        ^FO150,230^A0N,20^FB110,1,0,R^FH\^FD{PIECE_COUNT}^FS
        ^FT280,245^A0N,15^FH\^FDNO. OF PALLETS^FS
        ^FO420,232^A0N,20^FB110,1,0,R^FH\^FD{PALLET_NUMBER} {PLABEL_lblOf} {PALLET_COUNT}^FS
        ^FT10,270^A0N,15^FH\^FD{PLABEL_Label7}^FS
        ^FO130,257^A0N,20^FB130,1,0,R^FH\^FD{ORDER_NUMBER}^FS
        ^FT275,270^A0N,15^FH\^FD{PLABEL_lblOrder}^FS
        ^FO400,255^A0N,20^FB130,2,0,R^FH\^FD{CUSTOMER_ORDER_NUMBER}^FS
        ^FT10,315^A0N,15^FH\^FD{PLABEL_Label8}^FS
        ^FO145,300^A0N,20^FH\^FD{ADDITIONAL_INFO}^FS
        ^FT10,365^A0N,15^FD{PLABEL_lblMadeIn}:^FS
        ^FO145,360^A0N,20^FD{COMPANY_NAME}^FS
        ^FT275,365^A0N,15^FH\^FD{PLABEL_Label3}^FS
        ^FO400,360^A0N,20^FB130,2,0,R^FD{SHIP_DATE}^FS
        ^FO0,0^GFA,02304,02304,00036,:Z64:eJztk7GL01Acx39pWpPhaFIoiJDTUh2Kk6ugtQ7i6uTkIAjuBYeArX1wg0GEmwsWCt50JwpOp3fUlJyXJZhdchDJoFOacENfLs88X5uoHZr6B9gv5P1C8s2H7/v9XgDWWutf0vbnpbb0ZXG+CjSY19ZSD0Wpx83ncFT/46nm5OBTQDlhpZnDEaZpkA67lJw8gne2C8Orw6SAas1aDmcc0nHQc8mlMb2Jl+eR9C3qYeahXnILM44GIjSQCCAidp95OGOMu7dJd0q6BFochnPQRSzapg7HmceOPQ+rHI6+ux3G4RMow1PGKSsI3mYeMzKMGyoXhVNdVVkvFPm+3K5U5AfKHflu9TeHeofUiOgE4RlnRJIk/jQgZMMmk1G6r88RNZUe252J1IDlIdbR4/bgxLEUyzp+knLcmD4f9bZOXQnhgHH2Ez+5/KFvYcX3/WbK+RaZAlH5MJAgZC3nL+hHD9v9gXNvxjmfemg82U5UPj6z30Qu4xyyzx8dDKwfG198/10208i0L6pCSO2foQst/lXnWafdP3HIpmWZzcxz4PmSKnh0OzplnEKhVm/U2fNZb+pi2qDedcORZhwhDIO/M+KchYE1RKSJGqBdNNTQwtyXz7cFeec5FZqv13L+iwUIyKsc3Ojl148v3g9XcbhqRa5WSyvz8Fde13d29nLOc8YpVYpFrrQqzlpr/Tf6BUxE7So=:AFBC
        ^PQ1,0,1,Y^XZ

        ^XZ
        ";
    }
}
