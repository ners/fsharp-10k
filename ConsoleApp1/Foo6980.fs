namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6980 =
    | Foo of Foo6979
    | Bar

[<RequireQualifiedAccess>]
module Foo6980 =
    let foo: Foo6980 = Foo6980.Foo Foo6979.foo

    let tryGetFoo (foo: Foo6980) : Foo6979 option =
        match foo with
        | Foo6980.Foo foo -> Some foo
        | Foo6980.Bar -> None
