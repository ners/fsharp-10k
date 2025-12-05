namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6448 =
    | Foo of Foo6447
    | Bar

[<RequireQualifiedAccess>]
module Foo6448 =
    let foo: Foo6448 = Foo6448.Foo Foo6447.foo

    let tryGetFoo (foo: Foo6448) : Foo6447 option =
        match foo with
        | Foo6448.Foo foo -> Some foo
        | Foo6448.Bar -> None
