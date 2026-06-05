using GRAFTECH.Models;
using GRAFTECH.Models.req;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;

namespace GRAFTECH.Services
{
    public class ElectrodeService
    {
        private readonly SqlService _sqlService = new SqlService();
        public Result<List<ElectrodeDetail>> GetElectrodeDetail(int Order_ID)
        {
            var result = _sqlService.GetElectrodeDetail(Order_ID);
            if (!result.IsSuccess)
                return Result<List<ElectrodeDetail>>.Failure(result.Message);
            return Result<List<ElectrodeDetail>>.Success(result.Data);
        }
        public Result<string> SaveElectrode(SaveElectrode req)
        {
            string PinPnLn = string.Empty;
            if (req.Precet == "Y")
                PinPnLn = _sqlService.GetPinPn(req.NippleID).Data;

            if (PinPnLn != req.PinPNOrd && !req.isSupervisorAuthenticated)
                return Result<string>.Failure("ShowMp1");

            var result = _sqlService.InsertPresetPinsMchMaster(
                req.Order_ID,
                req.BosNumber,
                req.SizeCode,
                req.Package,
                req.NippleID,
                req.Lecture,
                req.Torque);

            if (result.Message != "Exitoso")
                return Result<string>.Failure(result.Message);

            return Result<string>.Success("Informacion guardada exitosamente");
        }
        public Result<string> EditElectrode(EditElectrodeReq req)
        {
            try
            {
                req.NippleID = req.NippleID.ToUpper();

                var validPin = _sqlService.ExistsNiple(req.NippleID, req.FO_Number);
                //var validPin = 1;
                if (validPin == 0)
                    return Result<string>.Failure("No se encontró el niple");

                if (validPin < 0)
                    return Result<string>.Failure("El niple ya está asignado a otra pieza");

                var pinPnLn = _sqlService.GetPinPn(req.NippleID);

                if (pinPnLn.Data != req.PinPNOrd && !req.isSupervisorAuthenticated)
                    return Result<string>.Failure("ShowMp1");

                var year = GetYear(req.NippleID);

                var result = _sqlService.UpdatePresetPinsMchMaster(
                    req.Order_Detail_ID,
                    req.FO_Number,
                    req.BosNumber,
                    year,
                    req.NippleID,
                    req.Lecture,
                    req.PalletNumber,
                    req.TruckNumber,
                    req.Torque
                );

                if (result.Message != "Exitoso")
                    return Result<string>.Failure(result.Message);

                return Result<string>.Success("Informacion guardada exitosamente");
            }
            catch (Exception ex)
            {
                return Result<string>.Failure("Error interno: " + ex.Message);
            }
        }
        private string GetYear(string nippleId)
        {
            string year;

            if (nippleId.StartsWith("M") || nippleId.StartsWith("S"))
                year = nippleId.Substring(1, 1);
            else
                year = nippleId.Substring(0, 1);

            string actualYear = DateTime.Today.Year.ToString();
            actualYear = actualYear.Remove(3, 1);

            return actualYear + year;
        }
        public Result<bool> VerifyElectrode(int Order_ID)
        {
            var result = _sqlService.VerifyElectrodes(Order_ID);
            if (!result.IsSuccess)
                return Result<bool>.Failure(result.Message);
            return Result<bool>.Success(result.Data);
        }
        public Result<string> VerifyPwdSup(PwdSupReq req)
        {
            var result = _sqlService.GetPwdSup();

            if (DateTime.Now > result.Mch_DueDate)
            {
                return Result<string>.Failure("Contraseña expirada");
            }

            if (req.PwdSup != result.Mch_Password)
            {
                return Result<string>.Failure("Contraseña invalida");
            }

            if (req.UpdPin == "Y")
            {
                var edit = new EditElectrodeReq
                {
                    Order_Detail_ID = req.Order_Detail_ID,
                    FO_Number = req.FO_Number,
                    BosNumber = req.BosNumber,
                    NippleID = req.NippleID,
                    Lecture = req.Lecture,
                    PalletNumber = req.PalletNumber,
                    TruckNumber = req.TruckNumber,
                    Torque = req.Torque
                };

                var resultUpdate = UpdatePins(edit);
                if (!resultUpdate.IsSuccess)
                    return Result<string>.Failure(resultUpdate.Message);
            }
            else
            {
                var saveElectrode = new SaveElectrode
                {
                    Order_ID = req.Order_ID,
                    BosNumber = req.BosNumber,
                    SizeCode = req.SizeCode,
                    Package = req.Package,
                    NippleID = req.NippleID,
                    Lecture = req.Lecture,
                    Torque = req.Torque,
                    Precet = req.Precet
                };
                var resultSave = SavePins(saveElectrode);
                if (!resultSave.IsSuccess)
                    return Result<string>.Failure(resultSave.Message);
            }

            return Result<string>.Success("Informacion guardada exitosamente");
        }
        public Result<string> UpdatePins(EditElectrodeReq req)
        {
            var year = GetYear(req.NippleID);
            var result = _sqlService.UpdatePresetPinsMchMaster(
                    req.Order_Detail_ID,
                    req.FO_Number,
                    req.BosNumber,
                    year,
                    req.NippleID,
                    req.Lecture,
                    req.PalletNumber,
                    req.TruckNumber,
                    req.Torque
            );

            if (result.Message != "Exitoso")
                return Result<string>.Failure(result.Message);

            return Result<string>.Success("Informacion guardada exitosamente");
        }
        public Result<string> SavePins(SaveElectrode req)
        {
            var result = _sqlService.InsertPresetPinsMchMaster(
                req.Order_ID == 1 ? 0 : req.Order_ID,
                req.BosNumber,
                req.SizeCode,
                req.Package,
                req.NippleID,
                req.Lecture,
                req.Torque
            );

            if (result.Message != "Exitoso")
                return Result<string>.Failure(result.Message);

            return Result<string>.Success("Informacion guardada exitosamente");
        }
    }
}