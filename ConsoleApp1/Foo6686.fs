namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6686 =
    | Foo of Foo6685
    | Bar

[<RequireQualifiedAccess>]
module Foo6686 =
    let foo: Foo6686 = Foo6686.Foo Foo6685.foo

    let tryGetFoo (foo: Foo6686) : Foo6685 option =
        match foo with
        | Foo6686.Foo foo -> Some foo
        | Foo6686.Bar -> None
