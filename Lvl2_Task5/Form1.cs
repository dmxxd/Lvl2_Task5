using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lvl2_Task5
{
 
        public partial class Form1 : Form
        {
            int[] array;
            int currentIndex = 0;

            public Form1()
            {
                InitializeComponent();
                InitializeCustomInput(); // скрываем панель ввода при запуске
            }

            private void InitializeCustomInput()
            {
                panelCustomInput.Visible = false;
            }

            private void btnCreate_Click(object sender, EventArgs e)
            {
                try
                {
                    array = new int[] { 1, 2, 3, 4, 5 };
                    DisplayArray(array, listBoxOriginal);
                    btnShift.Enabled = true;
                    btnReset.Enabled = true;
                    panelCustomInput.Visible = false;
                    lblStatus.Text = "Исходный массив [1,2,3,4,5] создан";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
            // панель ввода своего массива
            private void btnCustomArray_Click(object sender, EventArgs e)
            {
                panelCustomInput.Visible = true;
                // очищаем поля ввода
                txtCustom1.Clear();
                txtCustom2.Clear();
                txtCustom3.Clear();
                txtCustom4.Clear();
                txtCustom5.Clear();
                lblStatus.Text = "Введите 5 чисел в поля ниже";
            }
            // подтверждение ввода своего массива
            private void btnSubmitCustom_Click(object sender, EventArgs e)
            {
                try
                {
                    int[] tempArray = new int[5]; // временный массив

                    // проверяем все поля и преобразуем числа
                    if (!int.TryParse(txtCustom1.Text, out tempArray[0]) ||
                        !int.TryParse(txtCustom2.Text, out tempArray[1]) ||
                        !int.TryParse(txtCustom3.Text, out tempArray[2]) ||
                        !int.TryParse(txtCustom4.Text, out tempArray[3]) ||
                        !int.TryParse(txtCustom5.Text, out tempArray[4]))
                    {
                        MessageBox.Show("Пожалуйста, введите корректные целые числа во все поля!",
                            "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    array = tempArray; // сохраняем в основной массив
                    DisplayArray(array, listBoxOriginal);
                    btnShift.Enabled = true;
                    btnReset.Enabled = true;
                    panelCustomInput.Visible = false;
                    lblStatus.Text = "Пользовательский массив создан";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void btnCancelCustom_Click(object sender, EventArgs e)
            {
                panelCustomInput.Visible = false;
                lblStatus.Text = "Ввод отменен";
            }

            private void btnShift_Click(object sender, EventArgs e)
            {
                if (array != null && array.Length > 0) // проверяем, что массив существует
                {
                    int lastElement = array[array.Length - 1]; // сохраняем последний элемент1

                    for (int i = array.Length - 1; i > 0; i--) // сдвигаем все элементы в право на 1 позицию
                    {
                        array[i] = array[i - 1];
                    }
                    array[0] = lastElement; // последний элемент в начало

                    DisplayArray(array, listBoxResult);
                    lblResult.Text = "Массив после сдвига вправо:";
                }
            }

            private void btnReset_Click(object sender, EventArgs e)
            {
                array = null; // обнуляем массив
                listBoxOriginal.Items.Clear();
                listBoxResult.Items.Clear();
                btnShift.Enabled = false;
                btnReset.Enabled = false;
                panelCustomInput.Visible = false;
                lblStatus.Text = "Нажмите 'Создать массив' для начала";
                lblResult.Text = "Результат:";
            }

            private void DisplayArray(int[] arr, ListBox listBox)
            {
                listBox.Items.Clear();
                for (int i = 0; i < arr.Length; i++) // проходим по массиву
                {
                    listBox.Items.Add($"array[{i}] = {arr[i]}"); // добавляем каждый элемент
                }
            }
        }
    }
