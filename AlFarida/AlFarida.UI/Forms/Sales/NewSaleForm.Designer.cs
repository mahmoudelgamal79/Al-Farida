using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using DocumentFormat.OpenXml.Presentation;
using AlFarida.Core.Models;
using AlFarida.UI.Forms;
using AlFarida.UI.Forms.Auth;
using AlFarida.UI.Forms.Sales;
using AlFarida.UI.Themes;
using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Security.Policy;
using System.Windows.Forms;
using ZXing.Aztec.Internal;

namespace AlFarida.UI.Forms.Sales
{
    partial class NewSaleForm

    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "NewSaleForm";
        }

        #endregion
    }
}


