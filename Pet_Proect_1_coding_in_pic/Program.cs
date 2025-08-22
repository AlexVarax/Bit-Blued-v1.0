using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Media;


static void reduction_zero(byte[] array, int i)
{
    if (array[i] % 2 == 1)
    {
        if (array[i] >= 250) array[i]--;
        else array[i]++;
    } 
}

static void reduction_unity(byte[] array, int i)
{
    if (array[i] % 2 == 0)
    {
        if (array[i] >= 250) array[i]--;
        else array[i]++;
    }
}

static bool[] Conversion_Binary_Code(string input_message)
{
    // Кодирование сообщения, где на вход даётся строка
    char[] input_mess_array = input_message.ToCharArray();
    int len_message = input_mess_array.Length;
    bool[] output_bool_array = new bool[len_message*8+30];

    for (int i = 0; i < 30; i++)
    {
        if (len_message%2 == 1)
        {
            output_bool_array[i] = true;
        } 
        else
        {
            output_bool_array[i] = false;
        }
        len_message = len_message >> 1;
    }

    int ind_in_output = 30;
    int letter;

    for (int i = 0; i < input_mess_array.Length; i++)
    {
        letter = Convert.ToInt32(input_mess_array[i]);

        for (int j = 7; j >= 0; j--)
        {
            if (letter % 2 == 1)
            {
                output_bool_array[j+ind_in_output] = true;
            }
            else
            {
                output_bool_array[j + ind_in_output] = false;
            }
            letter = letter >> 1;
        }

        ind_in_output += 8;
    }

    return output_bool_array;
}

static string Decoding_Binary_Code(bool[] input_bin_message)
{
    // Раскодирование сообщения по входному массиву булевых значений
    int[] power_two = new int[8];
    int pow_2 = 1;
    for (int z = 0; z < 8; z++)
    {
        power_two[z] = pow_2;
        pow_2 = pow_2 * 2;
    }

    char[] output_array_char = new char[input_bin_message.Length/8];
    int letter;

    int i = 0;
    int j = 7;
    int ind_output = 0;
 
    while (i < input_bin_message.Length)
    {
        letter = 0;
        while (j >= 0)
        {
            if (input_bin_message[i]) letter += power_two[j];
            j--;
            i++;
        }

        output_array_char[ind_output] = Convert.ToChar(letter);

        ind_output++;
        j = 7;
    }

    string output_string = string.Join("", output_array_char);

    input_bin_message = null;
    power_two = null;
    output_array_char = null;

    return output_string;
}

static string Input_Message_PNG(int len)
{
    len = (len-8)>>3;
    bool flag = true;
    string input_mess = "";

    while (flag)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Количество допустимых символов = {len}\nВводите сообщение на английском языке:");
        Console.ForegroundColor = ConsoleColor.White;
        input_mess = Console.ReadLine();
        char[] message = input_mess.ToCharArray();

        flag = false;
        if (input_mess.Length <= len)
        {
            for (int i = 0; i < message.Length; i++)
            {
                if (Convert.ToInt32(message[i]) >= 127)
                {
                    flag = true;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"В сообщение используется символ выходящий из ограничений ({message[i]}). Попробуйте изменить\n");
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                }
            }
        }
        else
        {
            flag = true;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Длина сообщения выходит из ограничения ({input_mess.Length}). Попробуйте укороить\n");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    return input_mess;
}

static (string, string) Path_To_File()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Введите путь до исходного файла PNG:");
    Console.ForegroundColor = ConsoleColor.White;
    string path_input = Console.ReadLine();

    while (!(File.Exists(path_input)))
    {
        Console.ForegroundColor= ConsoleColor.Red;
        Console.WriteLine($"\nФайла с адресом {path_input} не существует. Попробуйте заново");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Введите путь до исходного файла PNG:");
        Console.ForegroundColor = ConsoleColor.White;
        path_input = Console.ReadLine();
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Введите путь по которому сохранить новый PNG файл с закодированным сообщением:");
    Console.ForegroundColor = ConsoleColor.White;
    string path_output = Console.ReadLine();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\nПуть исходного файла ->   {path_input}");
    Console.WriteLine($"Путь нового файла ->    {path_output}\n");

    return (path_input, path_output);
}

static void Coding(string path, bool[] message)
{
    Image image = Image.FromFile(path);
    image.Save("temporary_file.bmp", ImageFormat.Bmp);

    byte[] array_byte = File.ReadAllBytes("temporary_file.bmp");

    int begin = 100;
    int ind_in_message = 0;

    int i = begin;
    while (ind_in_message < message.Length)
    {
        if ((i-17) % 4 != 0)
        {
            if (message[ind_in_message])
            {
                reduction_unity(array_byte, i);
            }
            else
            {
                reduction_zero(array_byte, i);
            }

            ind_in_message++;
        }

        i++;
    }

    File.WriteAllBytes("temporary_file.bmp", array_byte);
}

static int Сounting_Allowed_Char_JPG(int height, int width)
{
    // возращает кол-во символов помещающихся в JPG изображении заданного размер
    // будет позже, пока фокусируемся на PNG :)
    return height * width * 4;
}

static bool Signature_Verif_PNG(byte[] array_byte)
{
    if (array_byte[0] != 137) return false;
    if (array_byte[1] != 80) return false;
    if (array_byte[2] != 78) return false;
    if (array_byte[3] != 71) return false;
    if (array_byte[4] != 13) return false;
    if (array_byte[5] != 10) return false;
    if (array_byte[6] != 26) return false;
    if (array_byte[7] != 10) return false;

    return true;
}

static void Bypassing_Chunks(byte[] array_byte, byte[] desired_chunk, ref int ind, ref int len)
{
    int len_chunk = (array_byte[ind]*16777216) + (array_byte[ind+1]*65536) + (array_byte[ind+2]*256) + array_byte[ind+3];
    ind += 4;

    //Console.WriteLine($"{ind} {Convert.ToChar(array_byte[ind])}{Convert.ToChar(array_byte[ind+1])}{Convert.ToChar(array_byte[ind+2])}{Convert.ToChar(array_byte[ind+3])}");
    //ind += 4;

    if (array_byte[ind] == desired_chunk[0] && array_byte[ind+1] == desired_chunk[1] && array_byte[ind+2] == desired_chunk[2] && array_byte[ind+3] == desired_chunk[3])
    {
        len = len_chunk;
        ind += 4;
        return; 
    }

    ind += len_chunk+8;

    if (ind < array_byte.Length)
    {
        Bypassing_Chunks(array_byte, desired_chunk, ref ind, ref len);
        return;
    }
    else
    {
        ind = -1;
        len = -1;
        return;
    }
}

static byte[] Image_Cropping(string image_path)
{
    byte[] array = File.ReadAllBytes(image_path);

    int len_IDAT = 0, len_PLTE = 0;
    int i_IDAT = 8, i_PLTE = 8;
    int j = 0;

    Bypassing_Chunks(array, new byte[] { 80, 76, 84, 69 }, ref i_PLTE, ref len_PLTE);

    if (i_PLTE != -1) i_IDAT = i_PLTE + len_PLTE;

    Bypassing_Chunks(array, new byte[] { 80, 76, 84, 69 }, ref i_IDAT, ref len_IDAT);

    byte[] array_output = new byte[len_PLTE + len_IDAT + 1];

    if (i_PLTE != -1)
    {
        for (int i = i_PLTE; i < len_PLTE; i++)
        {
            array_output[j] = array[i];
            j++;
        }
    }

    for (int i = i_IDAT; i < len_IDAT; i++)
    {
        array_output[j] = array[i];
        j++;
    }

    return array_output;
}

static bool Coder_PNG()
{
    (string path_input, string path_output) = Path_To_File();

    int length = Convert.ToInt32(new System.IO.FileInfo(path_input).Length);
    bool[] message = Conversion_Binary_Code(Input_Message_PNG(length));

    Coding(path_input, message);

    Image image_output = Image.FromFile("temporary_file.bmp");
    image_output.Save(path_output, ImageFormat.Png);
    image_output.Dispose();
    File.Delete("temporary_file.bmp");

    return true;
}

static bool Decoder_PNG()
{
    try
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Введите путь до файла PNG с сообщением:");
        Console.ForegroundColor = ConsoleColor.White;
        string path = Console.ReadLine();

        while (!(File.Exists(path)))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nФайла с адресом {path} не существует. Попробуйте заново");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Введите путь до файла PNG с сообщением:");
            Console.ForegroundColor = ConsoleColor.White;
            path = Console.ReadLine();
        }

        Image image = Image.FromFile(path);
        image.Save("temporary_file.bmp", ImageFormat.Bmp);

        byte[] array_byte = File.ReadAllBytes("temporary_file.bmp");

        image.Dispose();
        File.Delete("temporary_file.bmp");

        int len_message = 0;
        int power_2 = 1;

        int i = 100;
        int ind_in_mess = 0;

        while (ind_in_mess < 30)
        {
            if ((i-17)%4 != 0)
            {
                if (array_byte[i] % 2 == 1)
                {
                    len_message += power_2;
                }
                power_2 = power_2 << 1;
                ind_in_mess++;
            }
            i++;
        }

        len_message *= 8;
        bool[] message = new bool[len_message];
        ind_in_mess = 0;

        while (ind_in_mess < len_message)
        {
            if ((i - 17) % 4 != 0)
            {
                if (array_byte[i] % 2 == 1)
                {
                    message[ind_in_mess] = true;
                }
                else
                {
                    message[ind_in_mess] = false;
                }
                ind_in_mess++;
            }

            i++;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nПолучено сообщение длииной {len_message/8} символов");

        Console.ForegroundColor= ConsoleColor.White;
        Console.WriteLine(Decoding_Binary_Code(message));

        return true;
    }
    catch
    {
        return false;
    }
}



static void Main(string[] args)
{
    // начало самой программы
    
    int menu;
    bool program = true;

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("Bit-blued 1.0\nЭто кодирововщик сообщения в изображении PNG и видео\nверсия 1.0\n");

    try
    {
        while (program)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(
                "Напиши:\n\t1 - если нужно закодировать в PNG\n\t2 - если нужно раскодировать из PNG\n\t3 - если нужно скрыть изображение PNG в изображение PNG\n\t4 - если нужно раскрыть изображение PNG в изображение PNG\n\t5 - если нужно закодировать в видео\n\t6 - если нужно раскодировать из видео\n\t7 - информация\n\t8 - для выхода\n-----------------------------------\n"
                );
            try
            {
                menu = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                menu = -1;
            }

            switch (menu)
            {
                case 1:
                    if (Coder_PNG())
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nСообщение успешно закодированно в файле");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Произошла ошибка :(");
                    }
                    
                    break;

                case 2:
                    if (!Decoder_PNG())
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Произошла ошибка :(");
                    }

                    break;

                case 3:
                    if (!Decoder_PNG())
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Произошла ошибка :(");
                    }

                    break;

                case 4:
                    if (!Decoder_PNG())
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Произошла ошибка :(");
                    }

                    break;

                case 5:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Будет во 2 версии :)");
                    break;

                case 6:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Будет во 2 версии :)");
                    break;

                case 7:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Уважаемый пользователь!");
                    Console.WriteLine("Настоящим уведомляем Вас, что предоставленная программа предоставляется «как есть» и не подразумевает никаких гарантий качества. \nМы не несём ответственности за любые проблемы или ущерб, возникшие в результате использования программы.\r\n\r\nОбращаем Ваше внимание, что использование программы в противозаконных целях строго запрещено и может повлечь за собой уголовную ответственность в соответствии с действующим законодательством.\n\n\rянв. 2025 Bit-Blued");
                    break;

                case 8:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("Увидимся ещё!)");
                    program = false;
                    continue;

                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Такой функции нет :(");
                    break;
            }

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("------Сессия завершена успешно------");

            Console.WriteLine();
        }
    }
    catch (Exception error)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("Произошла непредвиденная ошибка ^_^");
        Console.WriteLine(error.ToString());
        Console.WriteLine();
    }
}

Main(args);