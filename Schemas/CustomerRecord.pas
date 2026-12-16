unit CustomerRecord;

interface

type
  TCustomerRecord = packed record
    Status: LongInt;
    Code: string[8];
    Name: string[40];
    Name2: string[40];
    Street: string[30];
    City: string[30];
    Tax: string[16];
    Phone: string[19];
    Clas: string[9];
    Discount: string[9];
    DiscCut: string[9];
    ZipCode: string[9];
    OldBal: Real48;
    IntOff: ByteBool;
    CoaCode: string[8];
    Reserved1: array[0..5] of Byte;
    Fax: string[19];
    Max: Real48;
    Id: string[15];
    Reserved2: array[0..173] of Byte;
    Flags1_20: array[1..20] of Byte;
    Reserved3: array[0..57] of Byte;
  end;

implementation

end.
