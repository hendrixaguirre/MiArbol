using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiArbol
{
    public partial class FrmArbol : Form
    {
        public FrmArbol()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (tvNodo.SelectedNode == null)
            {
                tvNodo.SelectedNode.Nodes.Add(tbNodo.Text);
            }
            if (tvNodo.Nodes.Count == 0)
            {
                tvNodo.Nodes.Add(tbNodo.Text);
            }
            tvNodo.ExpandAll();
        }

        private void tvNodo_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == tvNodo.SelectedNode)
            {
                e.Graphics.FillRectangle(Brushes.LightBlue, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, tvNodo.Font, e.Bounds, Color.Black, TextFormatFlags.Default);
            }
            else
            {
                e.DrawDefault = true;
            }
        }
    }
}
