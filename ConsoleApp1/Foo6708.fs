namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6708 =
    | Foo of Foo6707
    | Bar

[<RequireQualifiedAccess>]
module Foo6708 =
    let foo: Foo6708 = Foo6708.Foo Foo6707.foo

    let tryGetFoo (foo: Foo6708) : Foo6707 option =
        match foo with
        | Foo6708.Foo foo -> Some foo
        | Foo6708.Bar -> None
