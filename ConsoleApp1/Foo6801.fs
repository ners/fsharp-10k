namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6801 =
    | Foo of Foo6800
    | Bar

[<RequireQualifiedAccess>]
module Foo6801 =
    let foo: Foo6801 = Foo6801.Foo Foo6800.foo

    let tryGetFoo (foo: Foo6801) : Foo6800 option =
        match foo with
        | Foo6801.Foo foo -> Some foo
        | Foo6801.Bar -> None
