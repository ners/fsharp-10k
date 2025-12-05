namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6662 =
    | Foo of Foo6661
    | Bar

[<RequireQualifiedAccess>]
module Foo6662 =
    let foo: Foo6662 = Foo6662.Foo Foo6661.foo

    let tryGetFoo (foo: Foo6662) : Foo6661 option =
        match foo with
        | Foo6662.Foo foo -> Some foo
        | Foo6662.Bar -> None
