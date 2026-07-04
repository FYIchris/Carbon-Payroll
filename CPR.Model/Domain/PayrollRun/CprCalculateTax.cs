using System;
using System.Collections.Generic;
using System.Text;

namespace CPR.Model.Domain.PayrollRun
{
    public class CprCalculateTax
    {
        //Current limitations:  - Assumes tax code 1257L
        //                      - Correct as of 2026

        public static readonly int TaxFreeBand = 12570;
        public static readonly int BasicBand = 50270;
        public static readonly int HigherBand = 125140;
        public static readonly int AdditionalBand = Int32.MaxValue;

        public static readonly decimal TaxFreeRate = 0.0M;
        public static readonly decimal BasicRate = 0.2M;
        public static readonly decimal HigherRate = 0.4M;
        public static readonly decimal AdditionalRate = 0.45M;

        public decimal GetEmployeeTax(decimal monthlyGross)
        {
            decimal[] bands = [ (TaxFreeBand/12), (BasicBand/12), (HigherBand/12), AdditionalBand ];
            decimal[] rates = [ TaxFreeRate, BasicRate, HigherRate, AdditionalRate ];

            decimal taxToPay = 0;

            decimal amountToTax = monthlyGross;
            decimal previousBand = 0;

            for (int i=0; i < bands.Length; i++)
            {
                var taxBandRange = bands[i] - previousBand;

                var taxableAtBand = amountToTax >= taxBandRange
                    ? taxBandRange
                    : amountToTax;

                taxToPay += (taxableAtBand * rates[i]);

                amountToTax -= taxableAtBand;

                if (amountToTax <= 0) break;

                previousBand = bands[i];
            }
            return taxToPay;
        }
    }
}
