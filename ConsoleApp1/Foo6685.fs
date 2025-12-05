namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6685 =
    | Foo of Foo6684
    | Bar

[<RequireQualifiedAccess>]
module Foo6685 =
    let foo: Foo6685 = Foo6685.Foo Foo6684.foo

    let tryGetFoo (foo: Foo6685) : Foo6684 option =
        match foo with
        | Foo6685.Foo foo -> Some foo
        | Foo6685.Bar -> None
