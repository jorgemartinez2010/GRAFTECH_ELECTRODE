using GRAFTECH.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.Services.Description;

namespace GRAFTECH.Services
{
    public class GenerateZpl
    {
        public List<LabelField> CreateLabelFieldsElectrode(ElectrodeLabel _label, string Language_Code)
        {

            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language_Code);

            return new List<LabelField>
            {
                new LabelField(Placeholders.CodeQR, _label.CodeQR),
                new LabelField(Placeholders.ELECTRODE_SIZE_MM, _label.ELECTRODE_SIZE_MM.ToString()),
                new LabelField(Placeholders.ELECTRODE_SIZE_INCHES, _label.ELECTRODE_SIZE_INCHES.ToString()),
                new LabelField(Placeholders.BOS_NUMBER, _label.BOS_NUMBER),
                new LabelField(Placeholders.IECNumber, _label.IECNumber),
                new LabelField(Placeholders.ELECTRODE_LENGTH_MM, _label.ELECTRODE_LENGTH_MM.ToString()),
                new LabelField(Placeholders.ELECTRODE_LENGTH_INCHES, _label.ELECTRODE_LENGTH_INCHES.ToString()),
                new LabelField(Placeholders.ELECTRODE_WEIGHT_KG, _label.ELECTRODE_WEIGHT_KG.ToString()),
                new LabelField(Placeholders.ELECTRODE_WEIGHT_POUNDS, _label.ELECTRODE_WEIGHT_POUNDS.ToString()),
                new LabelField(Placeholders.PIN_WEIGHT_KG, _label.PIN_WEIGHT_KG.ToString()),
                new LabelField(Placeholders.PIN_WEIGHT_POUNDS, _label.PIN_WEIGHT_POUNDS.ToString()),
                new LabelField(Placeholders.NET_WEIGHT_KG, _label.NET_WEIGHT_KG.ToString()),
                new LabelField(Placeholders.NET_WEIGHT_POUNDS, _label.NET_WEIGHT_POUNDS.ToString()),
                new LabelField(Placeholders.CodeBr, _label.CodeBr),

                new LabelField(Placeholders.LblElectrodeSize, Resources.Resx.Resource.ELABEL_lblElectrodeSize),
                new LabelField(Placeholders.LblSckSize, Resources.Resx.Resource.ELABEL_lblSocketSize),
                new LabelField(Placeholders.LblElectrodeLength, Resources.Resx.Resource.ELABEL_lblElectrodeLength),
                new LabelField(Placeholders.lblElectrodeWeight, Resources.Resx.Resource.ELABEL_lblElectrodeWeight),
                new LabelField(Placeholders.LblPinWeight, Resources.Resx.Resource.ELABEL_lblPinWeight),
                new LabelField(Placeholders.LblTotalWeight, Resources.Resx.Resource.ELABEL_lblTotalWeight),
                new LabelField(Placeholders.LblStatus, Resources.Resx.Resource.ELABEL_lblStatus),
                new LabelField(Placeholders.LabelMadeIn, Resources.Resx.Resource.ELABEL_lblMadeIn),
                new LabelField(Placeholders.LblBosNumberLbl, Resources.Resx.Resource.ELABEL_lblBosNumber)

            };
        }
        public List<LabelField> CreateLabelFieldsPallet(PalletLabel _label, string Language_Code)
        {
            var positionX = 60;
            if (Language_Code == "es-mx")
                positionX = 80;

            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language_Code);

            return new List<LabelField>
            {
                new LabelField(Placeholders.PALLET_NUMBER, _label.PALLET_NUMBER.ToString()),
                new LabelField(Placeholders.ORDER_NUMBER, _label.ORDER_NUMBER),
                new LabelField(Placeholders.Long_Name, _label.Long_Name.ToString()),
                new LabelField(Placeholders.ADDRESS_1, _label.ADDRESS_1.ToString()),
                new LabelField(Placeholders.ADDRESS_2, _label.ADDRESS_2),
                new LabelField(Placeholders.ADDRESS_3, _label.ADDRESS_3),
                new LabelField(Placeholders.ADDRESS_4, _label.ADDRESS_4.ToString()),
                new LabelField(Placeholders.SHIP_DATE, _label.SHIP_DATE.ToString()),
                new LabelField(Placeholders.CUSTOMER_ORDER_NUMBER, _label.CUSTOMER_ORDER_NUMBER.ToString()),
                new LabelField(Placeholders.STENCIL_SEQUENCE, _label.STENCIL_SEQUENCE.ToString()),
                new LabelField(Placeholders.STENCIL_SEQUENCE_LABEL, _label.STENCIL_SEQUENCE_LABEL.ToString()),
                new LabelField(Placeholders.NET_WEIGHT, _label.NET_WEIGHT.ToString()),
                new LabelField(Placeholders.NET_WEIGHT_LB, _label.NET_WEIGHT_LB.ToString()),
                new LabelField(Placeholders.GROSS_WEIGHT, _label.GROSS_WEIGHT.ToString()),
                new LabelField(Placeholders.GROSS_WEIGHT_LB, _label.GROSS_WEIGHT_LB.ToString()),
                new LabelField(Placeholders.PALLET_COUNT, _label.PALLET_COUNT.ToString()),
                new LabelField(Placeholders.PIECES_PER_PALLET, _label.PIECES_PER_PALLET.ToString()),
                new LabelField(Placeholders.PIECE_COUNT, _label.PIECE_COUNT.ToString()),
                new LabelField(Placeholders.COMPANY_NAME, _label.COMPANY_NAME),
                new LabelField(Placeholders.COMPANY_ADDRESS, _label.COMPANY_ADDRESS),
                new LabelField(Placeholders.ORDER_TYPE, _label.ORDER_TYPE),
                new LabelField(Placeholders.GRADE, _label.GRADE),
                new LabelField(Placeholders.DIAMETER_MM, _label.DIAMETER_MM.ToString()),
                new LabelField(Placeholders.LENGTH_MM, _label.LENGTH_MM.ToString()),
                new LabelField(Placeholders.ADDITIONAL_INFO, _label.ADDITIONAL_INFO),
                new LabelField(Placeholders.PART_NUMBER, _label.PART_NUMBER),
                new LabelField(Placeholders.Grade2, _label.Grade2),
                new LabelField(Placeholders.CodeBr, string.Concat(_label.GRADE,"KG",_label.GROSS_WEIGHT,"P",_label.PALLET_NUMBER,"OFP",_label.PALLET_COUNT)),

                new LabelField(Placeholders.LblTo, Resources.Resx.Resource.PLABEL_lblTo),
                new LabelField(Placeholders.LblOrderType, Resources.Resx.Resource.PLABEL_lblOrderType),
                new LabelField(Placeholders.LblDimensions, Resources.Resx.Resource.PLABEL_lblDimensions),
                new LabelField(Placeholders.LblGrade, Resources.Resx.Resource.PLABEL_lblGrade),
                new LabelField(Placeholders.LblNet, Resources.Resx.Resource.PLABEL_lblNet),
                new LabelField(Placeholders.Label1, Resources.Resx.Resource.PLABEL_Label1),
                new LabelField(Placeholders.LblGross, Resources.Resx.Resource.PLABEL_lblGross),
                new LabelField(Placeholders.Label2, Resources.Resx.Resource.PLABEL_Label2),
                new LabelField(Placeholders.LblPieces, Resources.Resx.Resource.PLABEL_lblPieces),
                new LabelField(Placeholders.LblPallet, Resources.Resx.Resource.PLABEL_lblPallet),
                new LabelField(Placeholders.LblOf, Resources.Resx.Resource.PLABEL_lblOf),
                new LabelField(Placeholders.Label7, Resources.Resx.Resource.PLABEL_Label7),
                new LabelField(Placeholders.LblOrder, Resources.Resx.Resource.PLABEL_lblOrder),
                new LabelField(Placeholders.Label8, Resources.Resx.Resource.PLABEL_Label8),
                new LabelField(Placeholders.LblMadeIn, Resources.Resx.Resource.PLABEL_lblMadeIn),
                new LabelField(Placeholders.Label3, Resources.Resx.Resource.PLABEL_Label3),

                new LabelField(Placeholders.LblToXPosition, positionX.ToString()),
            };
        }
        public string ApplyReplacements(string template, List<LabelField> fields)
        {
            string result = template;

            foreach (var field in fields)
            {
                result = result.Replace(field.Placeholder, field.Value);
            }

            return result;
        }
    }
}