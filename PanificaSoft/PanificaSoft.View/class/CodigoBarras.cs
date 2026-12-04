using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanificaSoft.View
{
    public  class CodigoBarras
    {
        public string Nome { get; set; }
        public float EscalaMinimaPermitida{ get; set; }
		public float EscalaMaximaPermitida{ get; set; }
		public float Largura { get; set; }
		public float Altura{ get; set; }
		public float TamanhoFonte { get; set; }		
		public float Escala { get; set; }
		public string CodigoPais { get; set; }
		public string CodigoFabrica { get; set; }
		public string CodigoProduto { get; set; }
		public string ChecarSomaDigito { get; set; }
       
       
        // Dígitos mão esquerda
        private string[] DigitoImparEsquerda = { "0001101", "0011001", "0010011", "0111101", 
										  "0100011", "0110001", "0101111", "0111011", 
										  "0110111", "0001011" };

        private string[] DigitoAteEsquerda = { "0100111", "0110011", "0011011", "0100001", 
										   "0011101", "0111001", "0000101", "0010001", 
										   "0001001", "0010111" };

        // Dígitos mão direita
        private string[] DigitoParDireita = { "1110010", "1100110", "1101100", "1000010", 
										"1011100", "1001110", "1010000", "1000100", 
										"1001000", "1110100" };

        private string ZonaCodigoBarras = "000000000";

        private string FinalCodigoBarras = "101";

        private string SeparadorCodigoBarras = "01010";

        public void DesenharCodigoBarrasEan13(System.Drawing.Graphics g, System.Drawing.Point pt)
        {
            Largura = 37.29f;
            Altura = 25.93f;
            //Escala = 1.0f;
            TamanhoFonte= 8.0f;
            float largura = this.Largura * this.Escala;
            float altura = this.Altura * this.Escala;
            //EAN13 Barcode deve ser um total de 113 módulos de largura.
            float tamanhoDaLinhaCodigoBarras = largura / 113f;

            //Salve o Estado Graphics
            System.Drawing.Drawing2D.GraphicsState gs = g.Save();
            //Defina a Unidade de Página para Inch porque todas as nossas medidas são em polegadas.
            g.PageUnit = System.Drawing.GraphicsUnit.Millimeter;

            //Definir a escala da página para 1, de modo milímetro representará um verdadeiro milímetro.
            g.PageScale = 1;

            System.Drawing.SolidBrush brush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);

            float xPosicao = 0;

            System.Text.StringBuilder strbEAN13 = new System.Text.StringBuilder();
            System.Text.StringBuilder sbTemporaria = new System.Text.StringBuilder();

            float xInicio = pt.X;
            float yInicio = pt.Y;
            float xFim = 0;

            System.Drawing.Font fonte = new System.Drawing.Font("Arial", this.TamanhoFonte * this.Escala);

            //Calcule o dígito de verificação.
            this.CalcularSomaDigitoChecado();

            sbTemporaria.AppendFormat("{0}{1}{2}{3}",
                this.CodigoPais,
                this.CodigoFabrica,
                this.CodigoProduto,
                this.ChecarSomaDigito);

            string sTemp = sbTemporaria.ToString();

            string PadraoEsquerda = "";
            //Converta os números da mão esquerda.
            PadraoEsquerda = ConverterEsquerdaPadrao(sTemp.Substring(0, 7));

            // Criar o código UPC.
            strbEAN13.AppendFormat("{0}{1}{2}{3}{4}{1}{0}",
                this.ZonaCodigoBarras, this.FinalCodigoBarras,
                PadraoEsquerda,
                this.SeparadorCodigoBarras,
                ConverterParaDigitoPadrao(sTemp.Substring(7), this.DigitoParDireita));

            string sTempUPC = strbEAN13.ToString();

            float alturaTexto = g.MeasureString(sTempUPC, fonte).Height;

            //Desenhar as linhas de código de barras.
            for (int i = 0; i < strbEAN13.Length; i++)
            {
                if (sTempUPC.Substring(i, 1) == "1")
                {
                    if (xInicio == pt.X)
                        xInicio = xPosicao;

                    //  salvar o número UPC abaixo do código de barras.
                    if ((i > 12 && i < 55) || (i > 57 && i < 101))
                        // Desenhe espaço para o número
                        g.FillRectangle(brush, xPosicao, yInicio, tamanhoDaLinhaCodigoBarras, altura - alturaTexto);
                    else
                        // Desenhar uma linha completa.
                        g.FillRectangle(brush, xPosicao, yInicio, tamanhoDaLinhaCodigoBarras, altura);
                }

                xPosicao += tamanhoDaLinhaCodigoBarras;
                xFim = xPosicao;
            }

            // Desenhar os números UPC abaixo da linha.
            xPosicao = xInicio - g.MeasureString(this.CodigoPais.Substring(0, 1), fonte).Width;
            float yPosicao = yInicio + (altura - alturaTexto);

            // Desenhe primeiro dígito do código do país.
            g.DrawString(sTemp.Substring(0, 1), fonte, brush, new System.Drawing.PointF(xPosicao, yPosicao));

            xPosicao += (g.MeasureString(sTemp.Substring(0, 1), fonte).Width + 43 * tamanhoDaLinhaCodigoBarras) -
                (g.MeasureString(sTemp.Substring(1, 6), fonte).Width);

            // Desenhe Número MFG.
            g.DrawString(sTemp.Substring(1, 6), fonte, brush, new System.Drawing.PointF(xPosicao, yPosicao));

            xPosicao += g.MeasureString(sTemp.Substring(1, 6), fonte).Width + (11 * tamanhoDaLinhaCodigoBarras);

            // Desenhe ID do produto.
            g.DrawString(sTemp.Substring(7), fonte, brush, new System.Drawing.PointF(xPosicao, yPosicao));

            //Restaurar o Estado Graphics.
            g.Restore(gs);
        }


        public System.Drawing.Bitmap CriarBitmapCodigoBarras()
        {
            Largura=37.29f;
            Altura= 25.93f;
            //Escala=1.0f;
            float LarguraTemporaria = (this.Largura * this.Escala) * 100;
            float AlturaTemporaria = (this.Altura * this.Escala) * 100;

            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap((int)LarguraTemporaria, (int)AlturaTemporaria);
            System.Drawing.Graphics grafico = System.Drawing.Graphics.FromImage(bmp);
            this.DesenharCodigoBarrasEan13(grafico, new System.Drawing.Point(0, 0));
            grafico.Dispose();
            return bmp;
        }

        private string ConverterEsquerdaPadrao(string sEsquerda)
        {
            switch (sEsquerda.Substring(0, 1))
            {
                case "0":
                    return CodigoPais0(sEsquerda.Substring(1));

                case "1":
                    return CodigoPais1(sEsquerda.Substring(1));

                case "2":
                    return CodigoPais2(sEsquerda.Substring(1));

                case "3":
                    return CodigoPais3(sEsquerda.Substring(1));

                case "4":
                    return CodigoPais4(sEsquerda.Substring(1));

                case "5":
                    return CodigoPais5(sEsquerda.Substring(1));

                case "6":
                    return CodigoPais6(sEsquerda.Substring(1));

                case "7":
                    return CodigoPais7(sEsquerda.Substring(1));

                case "8":
                    return CodigoPais8(sEsquerda.Substring(1));

                case "9":
                    return CodigoPais9(sEsquerda.Substring(1));

                default:
                    return "";
            }
        }


        private string CodigoPais0(string sEsquerda)
        {
            // 0 Odd Odd  Odd  Odd  Odd  Odd 
            return ConverterParaDigitoPadrao(sEsquerda, this.DigitoImparEsquerda);
        }



        private string CodigoPais1(string esquerda)
        {
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(esquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(esquerda.Substring(1, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(esquerda.Substring(2, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(esquerda.Substring(3, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(esquerda.Substring(4, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(esquerda.Substring(5, 1), this.DigitoAteEsquerda));
            return sReturn.ToString();
        }

        private string CodigoPais2(string sEsquerda)
        {
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoAteEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais3(string sEsquerda)
        {
            // 3 Odd Odd  Even Even Even Odd 
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoImparEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais4(string sEsquerda)
        {
            // 4 Odd Even Odd  Odd  Even Even 
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoAteEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais5(string sEsquerda)
        {
            // 5 Odd Even Even Odd  Odd  Even 
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoAteEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais6(string sEsquerda)
        {
            // 6 Odd Even Even Even Odd  Odd 
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoImparEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais7(string sEsquerda)
        {
            // 7 Odd Even Odd  Even Odd  Even
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoAteEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais8(string sEsquerda)
        {
            // 8 Odd Even Odd  Even Even Odd 
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoImparEsquerda));
            return sReturn.ToString();
        }


        private string CodigoPais9(string sEsquerda)
        {
            // 9 Odd Even Even Odd  Even Odd 
            System.Text.StringBuilder sReturn = new StringBuilder();
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(0, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(1, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(2, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(3, 1), this.DigitoImparEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(4, 1), this.DigitoAteEsquerda));
            sReturn.Append(ConverterParaDigitoPadrao(sEsquerda.Substring(5, 1), this.DigitoImparEsquerda));
            return sReturn.ToString();
        }
        private string ConverterParaDigitoPadrao(string inputNumero, string[] padrao)
        {
            System.Text.StringBuilder sbTemporaria = new StringBuilder();
            int Indice = 0;
            for (int i = 0; i < inputNumero.Length; i++)
            {
                Indice = Convert.ToInt32(inputNumero.Substring(i, 1));
                sbTemporaria.Append(padrao[Indice]);

            }
            return sbTemporaria.ToString();
        }

        public void CalcularSomaDigitoChecado()
        {
            string Temporaria = this.CodigoPais + this.CodigoFabrica + this.CodigoProduto;
            int Soma = 0;
            int Digito = 0;

            // Calculate the checksum digit here.
            //Calcule o dígito verificador aqui.
            for (int i = Temporaria.Length; i >= 1; i--)
            {
                Digito = Convert.ToInt32(Temporaria.Substring(i - 1, 1));
                if (i % 2 == 0)
                {	// odd
                    Soma += Digito * 3;
                }
                else
                {	// even
                    //ate
                    Soma += Digito * 1;
                }
            }

            int ChecarSoma = (10 - (Soma % 10)) % 10;
            this.ChecarSomaDigito = ChecarSoma.ToString();
        }

    }
}
