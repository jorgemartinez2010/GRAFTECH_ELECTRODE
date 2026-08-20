using GRAFTECH.Models;
using GRAFTECH.Models.req;
using GRAFTECH.Services;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GRAFTECH.Controllers
{
    public class HomeController : Controller
    {
        private readonly PrinterService _printerService;
        private readonly ElectrodeService _electrodeService;
        private readonly OrderService _orderService;
        public HomeController(PrinterService printerService, ElectrodeService electrodeService, OrderService orderService)
        {
            _printerService = printerService;
            _electrodeService = electrodeService;
            _orderService = orderService;
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetOrdersSelect()
        {
            var result = _orderService.GetOrdersSelect();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetOrderDetails(int Order_ID)
        {
            var result = _orderService.GetOrderDetails(Order_ID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetElectrodeDetail(int Order_ID)
        {
            var result = _electrodeService.GetElectrodeDetail(Order_ID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult VerifyElectrode(int Order_ID)
        {
            var result = _electrodeService.VerifyElectrode(Order_ID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetReorderPallets(int Order_ID)
        {
            var result = _orderService.RecalculatePallets(Order_ID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SaveElectrode(SaveElectrode electrode)
        {
            var result = _electrodeService.SaveElectrode(electrode);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult EditElectrode(EditElectrodeReq EditElectrode)
        {
            var result = _electrodeService.EditElectrode(EditElectrode);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> SendPrintElectrode(PrintElectrodeReq request)
        {
            var result = await _printerService.PrintElectrode(request.FO_Number, request.BOS_Number, request.Language);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> SendPrintPallet(PrintPalletReq request)
        {
            var result = await _printerService.PrintPallet(request.Order_ID, request.Pallet_Number, request.Language);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SendToDeleteOrderDetail(int Order_Detail_ID)
        {
            var result = _orderService.DeleteOrderDetail(Order_Detail_ID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult VerifyPwdSup(PwdSupReq req)
        {
            var result = _electrodeService.VerifyPwdSup(req);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult LogJsError(string message, string stack, string url)
        {
            if (!string.IsNullOrWhiteSpace(stack))
            {

                // Elimina " in C:\...\Archivo.cs:line 47"
                stack = Regex.Replace(
                    stack,
                    @"\s+in\s+.*?:line\s+\d+",
                    string.Empty);
            }

            Log.Error("===============================\nJS ERROR: {Message} | URL: {Url} | Stack: {Stack}",
                message, url, stack);

            return new HttpStatusCodeResult(200);
        }
        public ActionResult ErrorHandler()
        {
            return View("Error");
        }
    }
}