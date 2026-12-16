unit DetailRecord;

interface

type
  TDetailRecord = packed record
    Status: LongInt;
    InvCode: string[8];
    PrdCode: string[8];
    OldDescrip: string[30];
    ExtraDtl: string[9];
    Units: string[9];
    ExciseTax: Real48;
    ExciseType: Byte;
    Reserved1: array[0..2] of Byte;
    Disc: string[2];
    Taxable: ByteBool;
    Package: string[8];
    Surtax: string[6];
    PartialR: Real48;
    Measure: Word;
    TypChrg: AnsiChar;
    Reserved2: Byte;
    DepositDate: string[8];
    FlatRate: Real48;
    Price: string[12];
    Reserved3: Byte;
    BigCode: string[20];
    Description: string[50];
    VendorCode: string[8];
    Xtra4: Real48;
    Xtra5: Real48;
    Xtra6: ByteBool;
    Flags1_20: array[1..20] of Byte;
    Reserved4: Byte;
    Labor: ByteBool;
    Date: string[8];
  end;

implementation

end.
