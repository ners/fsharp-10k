namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6502 =
    | Foo of Foo6501
    | Bar

[<RequireQualifiedAccess>]
module Foo6502 =
    let foo: Foo6502 = Foo6502.Foo Foo6501.foo

    let tryGetFoo (foo: Foo6502) : Foo6501 option =
        match foo with
        | Foo6502.Foo foo -> Some foo
        | Foo6502.Bar -> None
