namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6802 =
    | Foo of Foo6801
    | Bar

[<RequireQualifiedAccess>]
module Foo6802 =
    let foo: Foo6802 = Foo6802.Foo Foo6801.foo

    let tryGetFoo (foo: Foo6802) : Foo6801 option =
        match foo with
        | Foo6802.Foo foo -> Some foo
        | Foo6802.Bar -> None
