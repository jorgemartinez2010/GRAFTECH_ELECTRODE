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
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al enviar a imprimir: {ex.Message} \nError en metodo SendToPrint() con parametros IP={ip}, Port={port}, Data={data}");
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
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al intentar imprimir el electrodo: {ex.Message} \nError en metodo PrintElectrode() con parametros FO_Number={FO_Number}, BosNumber={BosNumber}, Language_Code={Language_Code}");
                return Result<bool>.Failure("Ocurrió un error al intentar imprimir el electrodo.");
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
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al intentar imprimir el pallet: {ex.Message} \nError en metodo PrintPallet() con parametros Order_ID={Order_ID}, Pallet_Number={Pallet_Number}, Language_Code={Language_Code}");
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
            ^FD{ELABEL_lblElectrodeSize}^FS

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
            ^FD{ELABEL_lblBosNumber}^FS

            ^FO450,120
            ^A0N,45,45
            ^FD{BOS_NUMBER}^FS

            ^FO30,170
            ^A0N,30,30
            ^FD{ELABEL_lblSocketSize}^FS

            ^FO300,170
            ^A0N,30,30
            ^FD{IECNumber}^FS

            ^FO30,210
            ^A0N,30,30
            ^FD{ELABEL_lblElectrodeLength}^FS

            ^FO300,210
            ^A0N,30,30
            ^FD{ELECTRODE_LENGTH_MM} mm^FS

            ^FO450,210
            ^A0N,30,30
            ^FD{ELECTRODE_LENGTH_INCHES} in^FS

            ^FO30,250
            ^A0N,30,30
            ^FD{ELABEL_lblElectrodeWeight}^FS

            ^FO300,250
            ^A0N,30,30
            ^FD{ELECTRODE_WEIGHT_KG} kg^FS

            ^FO450,250
            ^A0N,30,30
            ^FD{ELECTRODE_WEIGHT_POUNDS} lb^FS

            ^FO30,290
            ^A0N,30,30
            ^FD{ELABEL_lblPinWeight}^FS

            ^FO300,290
            ^A0N,30,30
            ^FD{PIN_WEIGHT_KG} kg^FS

            ^FO450,290
            ^A0N,30,30
            ^FD{PIN_WEIGHT_POUNDS} lb^FS

            ^FO30,330
            ^A0N,30,30
            ^FD{ELABEL_lblTotalWeight}^FS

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
            ^PW800
            ^LH0,0
            ^FO5,5^GB790,595,2^FS
            ^FO5,100^GB790,2,2^FS
            ^FO5,245^GB790,2,2^FS
            ^FO5,285^GB790,2,2^FS
            ^FO5,325^GB790,2,2^FS
            ^FO5,365^GB790,2,2^FS
            ^FO5,405^GB790,2,2^FS
            ^FO5,475^GB790,2,2^FS
            ^FO5,545^GB790,2,2^FS
            ^FO395,245^GB2,230,2^FS
            ^FO395,245^GB2,160,2^FS
            ^FT380,70^A0N,32^FH\^FD{PLABEL_lblOrderType}^FS
            ^FT20,125^A0N,18^FH\^FD{PLABEL_lblTo}:^FS
            ^FT{PLABEL_ToXPosition},135^A0N,32^FH\^FD{Long_Name}^FS
            ^FT{PLABEL_ToXPosition},167^A0N,32^FH\^FD{ADDRESS_1}^FS
            ^FT{PLABEL_ToXPosition},200^A0N,32^FH\^FD{ADDRESS_2}^FS
            ^FT{PLABEL_ToXPosition},235^A0N,32^FH\^FD{ADDRESS_3}^FS
            ^FT15,270^A0N,18^FH\^FD{PLABEL_lblDimensions}^FS
            ^FO200,252^A0N,35^FB180,1,0,R^FH\^FD{DIAMETER_MM} x {LENGTH_MM}^FS
            ^FT405,270^A0N,18^FH\^FD{PLABEL_lblGrade}^FS
            ^FO600,252^A0N,35^FB180,1,0,R^FH\^FD{GRADE}^FS
            ^FT15,310^A0N,18^FH\^FD{PLABEL_lblNet} (KG)^FS
            ^FO220,292^A0N,35^FB160,1,0,R^FH\^FD{NET_WEIGHT}^FS
            ^FT405,310^A0N,18^FH\^FD{PLABEL_lblNet} (LB)^FS
            ^FO620,292^A0N,35^FB160,1,0,R^FH\^FD{NET_WEIGHT_LB}^FS
            ^FT15,350^A0N,18^FH\^FD{PLABEL_lblGross} (KG)^FS
            ^FO240,332^A0N,35^FB140,1,0,R^FH\^FD{GROSS_WEIGHT}^FS
            ^FT405,350^A0N,18^FH\^FD{PLABEL_lblGross} (LB)^FS
            ^FO620,332^A0N,35^FB160,1,0,R^FH\^FD{GROSS_WEIGHT_LB}^FS
            ^FT15,390^A0N,18^FH\^FD{PLABEL_lblPieces}^FS
            ^FO200,372^A0N,35^FB180,1,0,R^FH\^FD{PIECE_COUNT}^FS
            ^FT405,390^A0N,18^FH\^FD{PLABEL_lblPallet}^FS
            ^FO600,372^A0N,35^FB180,1,0,R^FH\^FD{PALLET_NUMBER} {PLABEL_lblOf} {PALLET_COUNT}^FS
            ^FT15,430^A0N,18^FH\^FD{PLABEL_Label7}^FS
            ^FO170,410^A0N,35^FB210,1,0,R^FH\^FD{ORDER_NUMBER}^FS
            ^FT405,430^A0N,18^FH\^FD{PLABEL_lblOrder}^FS
            ^FO600,410^A0N,35^FB180,2,0,R^FH\^FD{CUSTOMER_ORDER_NUMBER}^FS
            ^FT15,505^A0N,18^FH\^FD{PLABEL_Label8}^FS
            ^FO175,490^A0N,35^FH\^FD{ADDITIONAL_INFO}^FS
            ^FT15,570^A0N,18^FD{PLABEL_lblMadeIn}^FS
            ^FO80,560^A0N,35^FD{COMPANY_NAME}^FS
            ^FT405,570^A0N,18^FD{PLABEL_Label3}^FS
            ^FO540,560^A0N,35^FB240,1,0,R^FD{SHIP_DATE}^FS
            ^FO0,0^GFA,03072,03072,00032,:Z64:eJztk89r1EAUxydNQgKFZgd20ENKPElP0mNRaLKQ2GuEDJ6k/glb8Cgmdo9C909YvZX+E92lwv4F3oQOKnjwkgXBUHfzfLO76S4lExAEL/sCkx/f+eQ7780bQjaxiU2swjCM4C+Re7PVs0YZvav7kDXhGsBw9cI5v+OvA4gm3gIo1vwpXT5Un7bX9ZrwAKa3L2bEo8UDX9PLZv4YVm8mrRZSffELp5FPpxZ4uARripUQ6BuGhASdpNqHtNDBwSU4BamtRJpLHoae5HONYgkIpVqLthY6CP3cAcjUvBkiL7xy7p+YnHc4jzhPKp4Q50bqtbwGOdG8PM090IAHtK0xXALD8db/4qIvPOGXpK4OyKdwnOMfkCeEJWbMo4SYCY8rHqAvHHEIan4g+VTyFPPG5Ml6/sgXl+LQz8pzBX+Nmb1JRwCEJ4wv/YM1Hutb+hmAgh8AjKa+5FmLUZk63pcTINeRL8m0nsf669hBoM0W/jEPAhYTFlf+cv/7v+fFLy/qeOyfwQSLB5NF/nJY3Ofh3zhYP6mL2j5MAeB6AkcLngc8NFhi4H3p74OsP/RUPPYO1j8dz46Rx7ansgRtensAnDmf9nKnqOXx/OL+p+Pckjz6yi1IsAeXOp7/y77wvwurnsfEvEHu/8qtmfRvUdqS4/oB3H4nnvwQenFTx5PnPxmLGQ9M2fFhYEahEQUhXrWz/39skb0tHJShDV9bRM/UenZgN+nm8JVBzAZ/8b5xfeao234WmZ1YNeGLeHhwZp/uq/hv3acvjnbHXRUvxNn9nf2dA5U+GX123X1X9X9bXGW2/cBW6e2T8UfX7bpK/6+97BHyLxVyqzP6dLR74gYKfa/39sOp/djOFHoYBp2w3W7YgU38o/gDhDNZyg==:825E
            ^PQ1,0,1,Y^XZ
            ^XZ
        ";

        private readonly string s = @"
        ^XA
        ^PW800
        ^LH0,0
        ^FO5,5^GB790,595,2^FS
        ^FO5,100^GB790,2,2^FS
        ^FO5,245^GB790,2,2^FS
        ^FO5,285^GB790,2,2^FS
        ^FO5,325^GB790,2,2^FS
        ^FO5,365^GB790,2,2^FS




        ^FT15,310^A0N,18^FH\^FDNET WEIGHT (KG)^FS
        ^FO220,292^A0N,35^FB160,1,0,R^FH\^FD4591^FS

        ^FT405,310^A0N,18^FH\^FDNET WEIGHT (LB)^FS
        ^FO620,292^A0N,35^FB160,1,0,R^FH\^FD4591^FS

        ^FT15,350^A0N,18^FH\^FDGROSS WEIGHT (KG)^FS
        ^FO240,332^A0N,35^FB140,1,0,R^FH\^FD4612^FS
        ^FT405,350^A0N,18^FH\^FDGRO5SS WEIGHT (LB)^FS
        ^FO620,332^A0N,35^FB160,1,0,R^FH\^FD4612^FS
        ^FT15,390^A0N,18^FH\^FDNO. OF PIECES^FS
        ^FO200,372^A0N,35^FB180,1,0,R^FH\^FD2^FS
        ^FT405,390^A0N,18^FH\^FDNO. OF PALLETS^FS
        ^FO600,372^A0N,35^FB180,1,0,R^FH\^FD99 OF 99^FS
        ^FT15,430^A0N,18^FH\^FDGRAFTECH PO NO.^FS
        ^FO170,410^A0N,35^FB210,1,0,R^FH\^FD134257 602.0^FS
        ^FT405,430^A0N,18^FH\^FDCUSTOMER REF NO.^FS
        ^FO600,410^A0N,35^FB180,2,0,R^FH\^FD4501428500 10X72^FS
        ^FT15,505^A0N,18^FH\^FDADDITIONAL INFO^FS
        ^FO175,490^A0N,35^FH\^FDAdditional Info^FS
        ^FT15,570^A0N,18^FDORIGIN^FS
        ^FO175,560^A0N,35^FDMEXICO^FS
        ^FT405,570^A0N,18^FDSHIPPING DATE^FS
        ^FO540,560^A0N,35^FB240,1,0,R^FD15/Sep/2012^FS
        ^FO0,0^GFA,03072,03072,00032,:Z64:
        eJztk89r1EAUxydNQgKFZgd20ENKPElP0mNRaLKQ2GuEDJ6k/glb8Cgmdo9C909YvZX+E92lwv4F3oQOKnjwkgXBUHfzfLO76S4lExAEL/sCkx/f+eQ7780bQjaxiU2swjCM4C+Re7PVs0YZvav7kDXhGsBw9cI5v+OvA4gm3gIo1vwpXT5Un7bX9ZrwAKa3L2bEo8UDX9PLZv4YVm8mrRZSffELp5FPpxZ4uARripUQ6BuGhASdpNqHtNDBwSU4BamtRJpLHoae5HONYgkIpVqLthY6CP3cAcjUvBkiL7xy7p+YnHc4jzhPKp4Q50bqtbwGOdG8PM090IAHtK0xXALD8db/4qIvPOGXpK4OyKdwnOMfkCeEJWbMo4SYCY8rHqAvHHEIan4g+VTyFPPG5Ml6/sgXl+LQz8pzBX+Nmb1JRwCEJ4wv/YM1Hutb+hmAgh8AjKa+5FmLUZk63pcTINeRL8m0nsf669hBoM0W/jEPAhYTFlf+cv/7v+fFLy/qeOyfwQSLB5NF/nJY3Ofh3zhYP6mL2j5MAeB6AkcLngc8NFhi4H3p74OsP/RUPPYO1j8dz46Rx7ansgRtensAnDmf9nKnqOXx/OL+p+Pckjz6yi1IsAeXOp7/y77wvwurnsfEvEHu/8qtmfRvUdqS4/oB3H4nnvwQenFTx5PnPxmLGQ9M2fFhYEahEQUhXrWz/39skb0tHJShDV9bRM/UenZgN+nm8JVBzAZ/8b5xfeao234WmZ1YNeGLeHhwZp/uq/hv3acvjnbHXRUvxNn9nf2dA5U+GX123X1X9X9bXGW2/cBW6e2T8UfX7bpK/6+97BHyLxVyqzP6dLR74gYKfa/39sOp/djOFHoYBp2w3W7YgU38o/gDhDNZyg==:825E
        ^PQ1,0,1,Y^XZ
        ^XZ
        ";
    }
}
