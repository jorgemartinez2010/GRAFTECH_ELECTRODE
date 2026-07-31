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
        public List<LabelField> CreateLabelFieldsElectrode(string Language_Code)
        {

            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language_Code);

            return new List<LabelField>
            {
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
        public List<LabelField> CreateLabelFieldsPallet(string Language_Code)
        {

            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language_Code);

            return new List<LabelField>
            {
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