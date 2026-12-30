using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using SimpleEndianBinaryIO;

namespace SHARED_UHD_BIN_TPL
{
    public static class MainAction
    {
        public static void MainContinue(string[] args, bool isPS4NS, Endianness endianness)
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

            Console.WriteLine(SHARED_TOOLS.Shared.HeaderText());

            if (args.Length == 0)
            {
                Console.WriteLine("For more information read:");
                Console.WriteLine("https://github.com/JADERLINK/RE4-UHD-BIN-TPL-TOOLS");
                Console.WriteLine("Press any key to close the console.");
                Console.ReadKey();
            }
            else if (args.Length >= 1 && File.Exists(args[0]))
            {
                try
                {
                    //FileInfo
                    FileInfo fileInfo1 = new FileInfo(args[0]);
                    FileInfo fileInfo2 = null;

                    //extension
                    string file1Extension = fileInfo1.Extension.ToUpperInvariant();
                    string file2Extension = null;

                    Console.WriteLine("File1: " + fileInfo1.Name);

                    //verrifica o file2
                    if (args.Length >= 2 && File.Exists(args[1]))
                    {
                        fileInfo2 = new FileInfo(args[1]);
                        file2Extension = fileInfo2.Extension.ToUpperInvariant();
                        Console.WriteLine("File2: " + fileInfo2.Name);
                    }

                    ContinueActions(fileInfo1, file1Extension, fileInfo2, file2Extension, isPS4NS, endianness);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex);
                }

            }
            else
            {
                Console.WriteLine("File specified does not exist.");
            }

            Console.WriteLine("Finished!!!");
        }

        private static void ContinueActions(FileInfo fileInfo1, string file1Extension, FileInfo fileInfo2, string file2Extension, bool isPS4NS, Endianness endianness)
        {
            //diretorio, e nome do arquivo
            string baseDirectory = fileInfo1.DirectoryName;
            string baseName = Path.GetFileNameWithoutExtension(fileInfo1.Name);

            // path do TPL e se o nome do tpl é o proximo
            string tplFilePath = null;
            bool TplUseNextName = false;
            string idxuhdtplFilePath = null; 

            //stream
            Stream binFile = null;
            Stream tplFile = null;

            Stream idxuhdtplFile = null;
            Stream idxmaterialFile = null;

            Stream idxuuBinFile = null;
            Stream objFile = null;
            Stream smdFile = null;
            Stream mtlFile = null;

            Action CloseOpenedStreams = () => {
                binFile?.Close();
                tplFile?.Close();
                idxuhdtplFile?.Close();
                idxmaterialFile?.Close();
                idxuuBinFile?.Close();
                objFile?.Close();
                smdFile?.Close();
                mtlFile?.Close();
            };

            // verifica arquivos e posibilidades

            // arquivo 1
            switch (file1Extension)
            {
                case ".BIN":
                    binFile = fileInfo1.OpenRead();
                    break;
                case ".TPL":
                    tplFile = fileInfo1.OpenRead();
                    tplFilePath = fileInfo1.FullName;
                    break;
                case ".OBJ":
                    objFile = fileInfo1.OpenRead();
                    break;
                case ".SMD":
                    smdFile = fileInfo1.OpenRead();
                    break;
                case ".MTL":
                    mtlFile = fileInfo1.OpenRead();
                    break;
                case ".IDXUUBIN":
                    idxuuBinFile = fileInfo1.OpenRead();
                    break;
                case ".IDXUHDTPL":
                    idxuhdtplFile = fileInfo1.OpenRead();
                    idxuhdtplFilePath = fileInfo1.FullName;
                    break;
                case ".IDXMATERIAL":
                    idxmaterialFile = fileInfo1.OpenRead();
                    break;
                default:
                    Console.WriteLine("The file format is invalid: " + fileInfo1.Name);
                    return;
            }

            // arquivo 2
            if (file2Extension != null)
            {
                switch (file2Extension)
                {
                    case ".BIN":
                    case ".OBJ":
                    case ".SMD":
                    case ".IDXUUBIN":
                        Console.WriteLine("Pass this file as the first parameter: " + fileInfo2.Name);
                        CloseOpenedStreams();
                        return;
                    case ".TPL":
                        if (idxuuBinFile != null)
                        {
                            Console.WriteLine("You cannot pass an TPL together with a IDXUHDBIN file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (idxuhdtplFile != null)
                        {
                            Console.WriteLine("A TPL and IDXUHDTPL file together per parameter cannot be passed.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (tplFile == null)
                        {
                            tplFile = fileInfo2.OpenRead();
                            tplFilePath = fileInfo2.FullName;
                        }
                        else
                        {
                            Console.WriteLine("Cannot have two TPL files");
                            CloseOpenedStreams();
                            return;
                        }
                        break;
                    case ".IDXUHDTPL":
                        if (idxuuBinFile != null)
                        {
                            Console.WriteLine("You cannot pass an IDXUHDTPL together with a IDXUHDBIN file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (tplFile != null)
                        {
                            Console.WriteLine("A TPL and IDXUHDTPL file together per parameter cannot be passed.");
                            CloseOpenedStreams();
                            return;
                        }
                        if (idxuhdtplFile == null)
                        {
                            idxuhdtplFile = fileInfo2.OpenRead();
                            idxuhdtplFilePath = fileInfo2.FullName;
                        }
                        else
                        {
                            Console.WriteLine("Cannot have two IDXUHDTPL files.");
                            CloseOpenedStreams();
                            return;
                        }
                        break;
                    case ".IDXMATERIAL":
                        if (idxuuBinFile != null)
                        {
                            Console.WriteLine("You cannot pass an IDXMATERIAL together with a IDXUHDBIN file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (binFile != null)
                        {
                            Console.WriteLine("You cannot pass an IDXMATERIAL together with a BIN file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (mtlFile != null)
                        {
                            Console.WriteLine("You cannot pass an IDXMATERIAL together with a MTL file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (idxmaterialFile == null)
                        {
                            idxmaterialFile = fileInfo2.OpenRead();
                        }
                        else
                        {
                            Console.WriteLine("Cannot have two IDXMATERIAL files.");
                            CloseOpenedStreams();
                            return;
                        }
                        break;
                    case ".MTL":
                        if (idxuuBinFile != null)
                        {
                            Console.WriteLine("You cannot pass an MTL together with a IDXUHDBIN file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (binFile != null)
                        {
                            Console.WriteLine("You cannot pass an MTL together with a BIN file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (idxmaterialFile != null)
                        {
                            Console.WriteLine("You cannot pass an MTL together with a IDXMATERIAL file.");
                            CloseOpenedStreams();
                            return;
                        }
                        else if (mtlFile == null)
                        {
                            mtlFile = fileInfo2.OpenRead();
                        }
                        else
                        {
                            Console.WriteLine("Cannot have two MTL files.");
                            CloseOpenedStreams();
                            return;
                        }
                        break;
                    default:
                        Console.WriteLine("The file format is invalid: " + fileInfo2.Name);
                        CloseOpenedStreams();
                        return;
                }
            }


            //carregando arquivos adicionais
            switch (file1Extension)
            {
                case ".BIN":
                    // tenta caregar um tpl, caso não tenha sido declarado um
                    // se não tiver, fica sem mesmo.
                    if (tplFile == null && idxuhdtplFile == null)
                    {
                        string foundTplPath = TplFinder.Find(baseDirectory, baseName, out string foundTplName, out TplUseNextName);
                        if (foundTplPath != null)
                        {
                            Console.WriteLine("Load File: " + foundTplName);
                            tplFile = new FileInfo(foundTplPath).OpenRead();
                            tplFilePath = foundTplPath;
                        }
                        else
                        {
                            Console.WriteLine($"There is no TPL for the file: {fileInfo1.Name} (the MTL will not be created)");
                        }
                    }
                    break;
                case ".OBJ":
                case ".SMD":
                    // modo repack, tem que carregar o .IDXUUBIN
                    // requisita tambem o .MTL, caso não tenha sido declarado um .IdxMaterial

                    string idxbinFormat = ".idxuubin";
                    string idxbinFilePath = Path.Combine(baseDirectory, baseName + idxbinFormat);
                    if (File.Exists(idxbinFilePath))
                    {
                        Console.WriteLine("Load File: " + baseName + idxbinFormat);
                        idxuuBinFile = new FileInfo(idxbinFilePath).OpenRead();
                    }
                    else
                    {
                        Console.WriteLine($"{idxbinFormat} file does not exist, it is necessary to repack the BIN;");
                        CloseOpenedStreams();
                        return;
                    }

                    // versão com mtl
                    if (idxmaterialFile == null)
                    {
                        if (mtlFile == null)
                        {
                            string mtlFilePath = Path.Combine(baseDirectory, baseName + ".mtl");
                            if (File.Exists(mtlFilePath))
                            {
                                Console.WriteLine("Load File: " + baseName + ".mtl");
                                mtlFile = new FileInfo(mtlFilePath).OpenRead();
                            }
                            else
                            {
                                Console.WriteLine("MTL file does not exist, it is necessary to repack the BIN or pass the IDXMATERIAL file as the second parameter;");
                                CloseOpenedStreams();
                                return;
                            }

                        }
                    }
                    break;
                case ".IDXMATERIAL":
                    // não pode ter um idxmaterial sozinho
                    if (file2Extension == null)
                    {
                        Console.WriteLine("Only the IDXMATERIAL file cannot be passed as a parameter, also pass an IDXUHDTPL or TPL file.");
                        CloseOpenedStreams();
                        return;
                    }
                    break;
                default:
                    break;
            }

            //-----------
            //carrega os objetos arquivos.

            EXTRACT.UhdBIN uhdBIN = null;
            EXTRACT.MorphBIN Morph = null;
            EXTRACT.UhdTPL uhdTPL = null;
            SHARED_TOOLS.ALL.IdxMaterial material = null;

            REPACK.IdxUuBin idxbin = null;

            ALL.IdxMtl idxMtl = null;

            if (binFile != null) //.BIN
            {
                Console.WriteLine("Decoding BIN");
                uhdBIN = EXTRACT.UhdBinDecoder.Decoder(binFile, 0, out _, isPS4NS, endianness);
                material = ALL.IdxMaterialParser.Parser(uhdBIN);
                Morph = EXTRACT.MorphBinDecoder.Decoder(binFile, 0, uhdBIN.Header, endianness);
                binFile.Close();
            }

            if (tplFile != null) //.TPL
            {
                Console.WriteLine("Decoding TPL");
                uhdTPL = EXTRACT.UhdTplDecoder.Decoder(tplFile, 0, out _, isPS4NS, endianness);
                tplFile.Close();
            }

            if (idxuhdtplFile != null) //.IDXUHDTPL
            {
                Console.WriteLine("Processing IDXUHDTPL");
                uhdTPL = ALL.IdxUhdTplLoad.Load(idxuhdtplFile);
                idxuhdtplFile.Close();
            }

            if (idxmaterialFile != null) //.IDXMATERIAL
            {
                Console.WriteLine("Processing IDXMATERIAL");
                material = SHARED_TOOLS.ALL.IdxMaterialLoad.Load(idxmaterialFile);
                idxmaterialFile.Close();
            }

            if (idxuuBinFile != null) //.IDXUUBIN
            {
                Console.WriteLine("Loading IDXUUBIN");
                idxbin = REPACK.IdxUuBinLoad.Load(idxuuBinFile);
                idxuuBinFile.Close();
            }

            if (mtlFile != null) //.MTL
            {
                Console.WriteLine("Processing MTL");
                REPACK.MtlLoad.Load(mtlFile, out idxMtl);
                // o mtlFile é fechado no metodo acima.
            }

            // arruma nome do TPL no repack
            string repackTplBaseName = 
                idxuhdtplFilePath != null ? Path.GetFileNameWithoutExtension(idxuhdtplFilePath):
                tplFilePath != null ? Path.GetFileNameWithoutExtension(tplFilePath) :
                TplFinder.GetTplBaseName(idxbin?.TplUseNextName ?? false, baseName);

            // cria arquivos
            if (file1Extension == ".IDXUUBIN") // repack sem modelo 3d
            {
                Console.WriteLine("Repacking with the IDXUUBIN file");

                material = new SHARED_TOOLS.ALL.IdxMaterial();
                material.MaterialDic = new Dictionary<string, SHARED_TOOLS.ALL.MaterialPart>();

                SHARED_TOOLS.REPACK.FinalBoneLine[] boneLines = REPACK.BinRepack.GetBoneLines(idxbin.Bones, endianness);
                REPACK.Structures.FinalStructure final = REPACK.BinRepack.MakeFinalStructure(new REPACK.Structures.IntermediaryLevel2());

                // cria arquivos
                Console.WriteLine("Creating file: " + baseName + ".BIN");
                string binFilePath = Path.Combine(baseDirectory, baseName + ".BIN");
                Stream binstream = File.Open(binFilePath, FileMode.Create);
                REPACK.BINmakeFile.MakeFile(binstream, 0, out _, final, boneLines, material,
                    idxbin.BonePairs, idxbin.UseAlternativeNormals, idxbin.UseWeightMap, idxbin.EnableBonepairTag,
                    idxbin.EnableAdjacentBoneTag, false, isPS4NS, endianness);
                binstream.Close();
            }
            else if (file1Extension == ".BIN") // modo extract
            {
                EXTRACT.OutputFiles.CreateSMD(uhdBIN, baseDirectory, baseName);
                EXTRACT.OutputFiles.CreateOBJ(uhdBIN, baseDirectory, baseName);
                EXTRACT.OutputFiles.CreateIdxBin(uhdBIN, baseDirectory, baseName, TplUseNextName);
                EXTRACT.OutputMaterial.CreateIdxMaterial(material, baseDirectory, baseName);

                if (tplFile != null) // cria somente um arquivo .idxuhdtpl somente se a origem for .tpl
                {
                    string _tplBaseName = Path.GetFileNameWithoutExtension(tplFilePath);
                    EXTRACT.OutputMaterial.CreateIdxUhdTpl(uhdTPL, baseDirectory, _tplBaseName);
                }
                if (uhdTPL != null) // caso tiver o conteudo de .tpl/.idxuhdtpl, é criado o .mtl
                {
                    var _idxMtl = ALL.IdxMtlParser.Parser(material, uhdTPL, isPS4NS);
                    EXTRACT.OutputMaterial.CreateMTL(_idxMtl, baseDirectory, baseName);
                }

                EXTRACT.OutputMorph.CreateMorphFiles(uhdBIN, Morph, baseDirectory, baseName);
            }
            else if (file1Extension == ".OBJ") //repack with obj
            {
                Console.WriteLine("Repacking with the OBJ file");

                if (idxMtl != null)
                {
                    new REPACK.MtlConverter(baseDirectory).Convert(idxMtl, ref uhdTPL, out material);

                    EXTRACT.OutputMaterial.CreateIdxUhdTpl(uhdTPL, baseDirectory, repackTplBaseName + ".Repack");
                    EXTRACT.OutputMaterial.CreateIdxMaterial(material, baseDirectory, baseName + ".Repack");
                }

                SHARED_TOOLS.REPACK.FinalBoneLine[] boneLines = REPACK.BinRepack.GetBoneLines(idxbin.Bones, endianness);
                REPACK.Structures.FinalStructure final = null;

                {
                    byte ObjFileUseBone = (byte)idxbin.ObjFileUseBone;
                    bool CompressVertices = true; // é sempre true
                    SHARED_TOOLS.REPACK.Structures.IntermediaryStructure intermediaryStructure = null;
                    REPACK.BinRepack.RepackOBJ(objFile, CompressVertices, ObjFileUseBone, out intermediaryStructure, idxbin.UseAlternativeNormals, idxbin.UseVertexColor);
                    REPACK.Structures.IntermediaryLevel2 level2 = REPACK.BinRepack.MakeIntermediaryLevel2(intermediaryStructure);
                    final = REPACK.BinRepack.MakeFinalStructure(level2);
                }

                //checa limite de vertives
                if (final.Vertex_Position_Array.Length > ushort.MaxValue)
                {
                    Console.WriteLine("Warning: Number of vertices greater than the limit: " + final.Vertex_Position_Array.Length + ";");
                    Console.WriteLine("The limit is: " + ushort.MaxValue + ";");
                    Console.WriteLine("If this BIN is not used in a Scenario SMD, it will not work correctly;");
                }

                // cria arquivos
                Console.WriteLine("Creating file: " + baseName + ".BIN");
                Console.WriteLine("Below is the order of the mesh with the name of the material used:");
                string binFilePath = Path.Combine(baseDirectory, baseName + ".BIN");
                Stream binstream = File.Open(binFilePath, FileMode.Create);
                REPACK.BINmakeFile.MakeFile(binstream, 0, out _, final, boneLines, material,
                    idxbin.BonePairs, idxbin.UseAlternativeNormals, idxbin.UseWeightMap, idxbin.EnableBonepairTag, 
                    idxbin.EnableAdjacentBoneTag, idxbin.UseVertexColor, isPS4NS, endianness);
                binstream.Close();

                if (uhdTPL != null)
                {
                    Console.WriteLine("Creating file: " + repackTplBaseName + ".TPL");
                    string _tplFilePath = Path.Combine(baseDirectory, repackTplBaseName + ".TPL");
                    Stream tplstream = File.Open(_tplFilePath, FileMode.Create);
                    REPACK.TPLmakeFile.MakeFile(uhdTPL, tplstream, 0, out _, isPS4NS, endianness);
                    tplstream.Close();
                }
            }
            else if (file1Extension == ".SMD") //repack with smd
            {
                Console.WriteLine("Repacking with the SMD file");

                if (idxMtl != null)
                {
                    new REPACK.MtlConverter(baseDirectory).Convert(idxMtl, ref uhdTPL, out material);

                    EXTRACT.OutputMaterial.CreateIdxUhdTpl(uhdTPL, baseDirectory, repackTplBaseName + ".Repack");
                    EXTRACT.OutputMaterial.CreateIdxMaterial(material, baseDirectory, baseName + ".Repack");
                }

                SHARED_TOOLS.REPACK.FinalBoneLine[] boneLines = null;
                REPACK.Structures.FinalStructure final = null;

                {
                    bool CompressVertices = true; // é sempre true
                    SHARED_TOOLS.REPACK.Structures.IntermediaryStructure intermediaryStructure = null;
                    REPACK.BinRepack.RepackSMD(smdFile, CompressVertices, out intermediaryStructure, out boneLines, idxbin.UseAlternativeNormals, endianness);
                    REPACK.Structures.IntermediaryLevel2 level2 = REPACK.BinRepack.MakeIntermediaryLevel2(intermediaryStructure);
                    final = REPACK.BinRepack.MakeFinalStructure(level2);
                }

                //checa limite de vertives
                if (final.Vertex_Position_Array.Length > ushort.MaxValue)
                {
                    Console.WriteLine("Warning: Number of vertices greater than the limit: " + final.Vertex_Position_Array.Length + ";");
                    Console.WriteLine("The limit is: " + ushort.MaxValue + ";");
                    Console.WriteLine("If this BIN is not used in a Scenario SMD, it will not work correctly;");
                }

                // checa limite da combinações de pesos (WeightMap)
                if (final.WeightMaps.Length > byte.MaxValue)
                {
                    Console.WriteLine("Warning: Number of WeightMap combinations greater than limit: " + final.WeightMaps.Length + ";");
                    Console.WriteLine("The limit is: " + byte.MaxValue + ";");
                    Console.WriteLine("This BIN file in the base game will crash.");
                    Console.WriteLine("It will only work if you are using the Qingsheng DLL (X3DAudio1_7.dll),");
                    Console.WriteLine("with \"Allocate more memory for bones\" enabled.");
                    Console.WriteLine("Or use DLL Companion.");
                }

                // cria arquivos
                Console.WriteLine("Creating file: " + baseName + ".BIN");
                Console.WriteLine("Below is the order of the mesh with the name of the material used:");
                string binFilePath = Path.Combine(baseDirectory, baseName + ".BIN");
                Stream binstream = File.Open(binFilePath, FileMode.Create);
                REPACK.BINmakeFile.MakeFile(binstream, 0, out _, final, boneLines, material,
                    idxbin.BonePairs, idxbin.UseAlternativeNormals, idxbin.UseWeightMap, idxbin.EnableBonepairTag,
                    idxbin.EnableAdjacentBoneTag, false, isPS4NS, endianness);
                binstream.Close();

                if (uhdTPL != null)
                {
                    Console.WriteLine("Creating file: " + repackTplBaseName + ".TPL");
                    string _tplFilePath = Path.Combine(baseDirectory, repackTplBaseName + ".TPL");
                    Stream tplstream = File.Open(_tplFilePath, FileMode.Create);
                    REPACK.TPLmakeFile.MakeFile(uhdTPL, tplstream, 0, out _, isPS4NS, endianness);
                    tplstream.Close();
                }

            }
            else if (file1Extension == ".TPL" && file2Extension == null) // extrai so o arquivo tpl
            {
                EXTRACT.OutputMaterial.CreateIdxUhdTpl(uhdTPL, baseDirectory, baseName);
            }
            else if (file1Extension == ".IDXUHDTPL" && file2Extension == null) // faz repack do arquivo .idxuhdtpl
            {
                string _tplFilePath = Path.Combine(baseDirectory, baseName + ".TPL");
                Stream stream = File.Open(_tplFilePath, FileMode.Create);
                REPACK.TPLmakeFile.MakeFile(uhdTPL, stream, 0, out _, isPS4NS, endianness);
                stream.Close();
            }

            // outras situações
            else if (uhdTPL != null && material != null) // cria um .mtl com o tpl e idxmaterial
            {
                var _idxMtl = ALL.IdxMtlParser.Parser(material, uhdTPL, isPS4NS);
                EXTRACT.OutputMaterial.CreateMTL(_idxMtl, baseDirectory, baseName);
            }
            else if (idxMtl != null) // cria idxMaterial derivado do .mtl (pode usar o .tpl/.idxuhdtpl)
            {
                new REPACK.MtlConverter(baseDirectory).Convert(idxMtl, ref uhdTPL, out material);

                EXTRACT.OutputMaterial.CreateIdxUhdTpl(uhdTPL, baseDirectory, baseName + ".Repack");
                EXTRACT.OutputMaterial.CreateIdxMaterial(material, baseDirectory, baseName + ".Repack");
            }

        }

    }
}
