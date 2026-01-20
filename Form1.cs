using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace veri_yapilari_final2._ödev
{
    public partial class Form1 : Form
    {
        ikiliAgac tree=new ikiliAgac();
        public class ikiliAgacDugumu
        {
            public ikiliAgacDugumu sol;
            public ikiliAgacDugumu sag;
            public int data;
            public ikiliAgacDugumu(int data)
            {
                sol=null;
                sag = null;
                this.data = data;
            }
        }
        public class ikiliAgac
        {
            public ikiliAgacDugumu root;
            public ikiliAgac()
            {
                root=null;
            }
           public ikiliAgacDugumu Insert(ikiliAgacDugumu root,int data)
            {
                if(root==null)
                {
                    return new ikiliAgacDugumu(data);
                }
                if(data > root.data)
                {
                    root.sag = Insert(root.sag,data);
                }
                else if(data<root.data)
                {
                    root.sol = Insert(root.sol,data);
                }

                return root;
            }
           public ikiliAgacDugumu Delete(ikiliAgacDugumu root ,int data)
            {
                if(root==null)
                {
                    return root;
                }
                if(data > root.data)
                {
                    root.sag=Delete(root.sag,data);
                }
                else if(data < root.data)
                {
                    root.sol=Delete(root.sol,data);
                }
                else
                {
                    if(root.sol ==null)
                    {
                        return root.sag;
                    }
                    else if(root.sag==null)
                    {
                        return root.sol;
                    }
                    else
                    {
                        root.data=minDeger(root.sag);
                        root.sag=Delete(root.sag,root.data);
                    }
                }
                return root;
            }
            public void Preorder(ikiliAgacDugumu root,ListBox listbox2)
            {
                if(root==null)
                {
                    return;
                }
                listbox2.Items.Add(root.data+" ");
                Preorder(root.sol,listbox2);
                Preorder(root.sag,listbox2);
            }
            public void Inorder(ikiliAgacDugumu root,ListBox listbox3)
            {
                if(root ==null)
                {
                    return;
                }
                Inorder(root.sol,listbox3);
                listbox3.Items.Add(root.data+" ");
                Inorder(root.sag,listbox3);
            }
            public void Postorder(ikiliAgacDugumu root,ListBox listbox4)
            {
                if(root ==null)
                {
                    return;
                }
                Postorder(root.sol,listbox4);
                Postorder(root.sag,listbox4);
                listbox4.Items.Add(root.data+" ");
            }
            
            public bool agactaSilinecekVarMi(ikiliAgacDugumu root,int data)
            {
                ikiliAgacDugumu temp = root;
                while (temp !=null)
                {
                    if(temp.data ==data)
                    {
                        return true;
                    }
                    if(data < temp.data)
                    {
                        temp = temp.sol;
                    }
                    else
                    {
                        temp=temp.sag;
                    }
                }
                return false;
            }
            public int minDeger(ikiliAgacDugumu root)
            {
                int enKucuk=root.data;
                while(root.sol !=null)
                {
                    enKucuk=root.sol.data;
                    root=root.sol;
                }
                return enKucuk;
            }
            public void agactakiDugumleriGöster(ikiliAgacDugumu root,string konum, ListBox listBox1)
            {
                if(root ==null)
                {
                    return;
                }
                listBox1.Items.Add(root.data + " - " + konum);

                agactakiDugumleriGöster(root.sol, konum+ " -sol", listBox1);

                agactakiDugumleriGöster(root.sag, konum+ " -sağ", listBox1);
            }
            public int duzeyBul(ikiliAgacDugumu root,int data)
            {
                int duzey = 0;
                ikiliAgacDugumu temp = root;
                while(temp !=null)
                {
                    if(temp.data == data)
                    {
                        return duzey;
                    }
                    if(data <temp.data)
                    {
                        temp = temp.sol;
                    }
                    else
                    {
                        temp=temp.sag;
                    }
                    duzey++;
                }
                return -1;
            }
            public int toplamDugumSayisi(ikiliAgacDugumu root)
            {
                if(root ==null)
                {
                    return 0;
                }
                return 1 + toplamDugumSayisi(root.sol) + toplamDugumSayisi(root.sag);
            }
            public int agacYuksekligiBulma(ikiliAgacDugumu root)
            {
                if(root==null)
                {
                    return -1;
                }
                int sol = agacYuksekligiBulma(root.sol);
                int sag = agacYuksekligiBulma(root.sag);
                if(sol>sag)
                {
                    return 1 + sol;
                }
                else
                {
                    return 1+sag;
                }
            }
            public void yapraklar(ikiliAgacDugumu root,ListBox listbox7)
            {
                if(root==null)
                {
                    return;
                }
                if(root.sol==null && root.sag ==null)
                {
                    listbox7.Items.Add(root.data + " ");
                }
                yapraklar(root.sol,listbox7);
                yapraklar(root.sag,listbox7);
            }
            public void AgacCiz( ikiliAgacDugumu root,Graphics g,int x, int y, int bosluk)
            {
                if (root == null)
                {
                    return;
                }
                g.DrawEllipse(Pens.Black, x, y, 40, 40);
                g.DrawString(root.data.ToString(),SystemFonts.DefaultFont, Brushes.Black, x + 12, y + 12 );

                if (root.sol != null)
                {
                    g.DrawLine(Pens.Black,
                        x + 20, y + 40,
                        x - bosluk + 20, y + 80);

                    AgacCiz(root.sol, g, x - bosluk, y + 80, bosluk / 2);
                }
                if (root.sag != null)
                {
                    g.DrawLine(Pens.Black,
                        x + 20, y + 40,
                        x + bosluk + 20, y + 80);

                    AgacCiz(root.sag, g, x + bosluk, y + 80, bosluk / 2);
                }
            }
        }
        public Form1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int eklenecekDugum=Convert.ToInt32(textBox1.Text);
            tree.root = tree.Insert(tree.root,eklenecekDugum);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int silinecekDugum = Convert.ToInt32(textBox2.Text);
            if(tree.agactaSilinecekVarMi(tree.root,silinecekDugum)==false)
            {
                MessageBox.Show("Silmek istediğiniz eleman ağaçta yok");
                return;
            }
            tree.root=tree.Delete(tree.root,silinecekDugum);
            MessageBox.Show("Eleman ağaçtan silindi");
        }
        private void button3_Click(object sender, EventArgs e)
        {
            int deger = Convert.ToInt32(textBox3.Text);
            int duzey = tree.duzeyBul(tree.root, deger);
            if (duzey == -1)
            {
                MessageBox.Show("Eleman ağaçta yok");
            }
            else
            {
                MessageBox.Show("Düğümün düzeyi: " + duzey);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if(tree.root==null)
            {
                MessageBox.Show("Boş ağaç");
                return;
            }
            tree.agactakiDugumleriGöster(tree.root, "kök", listBox1);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
            listBox5.Items.Clear();
            listBox6.Items.Clear();
            listBox7.Items.Clear();
            if (tree.root == null)
            {
                MessageBox.Show("Boş ağaç");
                return;
            }
            tree.Preorder(tree.root, listBox2);
            tree.Inorder(tree.root, listBox3);
            tree.Postorder(tree.root, listBox4);
            listBox5.Items.Add(tree.toplamDugumSayisi(tree.root));
            listBox6.Items.Add(tree.agacYuksekligiBulma(tree.root));
            tree.yapraklar(tree.root, listBox7);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (tree.root == null)
            {
                MessageBox.Show("Ağaç boş");
                return;
            }
            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            tree.AgacCiz(tree.root, g, pictureBox1.Width / 2, 20, pictureBox1.Width / 4);
            pictureBox1.Image = bmp;
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
