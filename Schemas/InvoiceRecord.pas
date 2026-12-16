unit InvoiceRecord;

interface

type
  TInvoiceRecord = packed record
    Status: LongInt;
    Vend: ByteBool;
    InvCode: string[8];
    CusCode: string[8];
    PoNumber: string[8];
    OrigDate: string[8];
    Method: string[9];
    IntDate: string[8];
    Reserved1: array[0..8] of Byte;
    Howpay: string[8];
    AdvName: string[28];
    AdvPhone: string[13];
    Reserved2: array[0..14] of Byte;
    OrigBal: Real48;
    CurrBal: Real48;
    DiscUsed: Real48;
    DiscTaken: Real48;
    Reserved3: array[0..11] of Byte;
    Stax: Real48;
    Id: string[15];
    Reserved4: array[0..15] of Byte;
    InvTyp: AnsiChar;
    Owing: ByteBool;
    Payable: ByteBool;
    StatCode: Byte;
    Reserved5: array[0..136] of Byte;
    Posted: ByteBool;
    Flags1_20: array[1..20] of Byte;
    Reserved6: array[0..5] of Byte;
    DueDate: string[8];
    Reserved7: array[0..9] of Byte;
    SubTotal: Real48;
    LaborTotal: Real48;
    Deposit: Real48;
    MaterialsTotal: Real48;
    Refund: Real48;
    Reserved8: array[0..22] of Byte;
  end;

implementation

end.
