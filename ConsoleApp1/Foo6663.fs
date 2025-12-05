namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6663 =
    | Foo of Foo6662
    | Bar

[<RequireQualifiedAccess>]
module Foo6663 =
    let foo: Foo6663 = Foo6663.Foo Foo6662.foo

    let tryGetFoo (foo: Foo6663) : Foo6662 option =
        match foo with
        | Foo6663.Foo foo -> Some foo
        | Foo6663.Bar -> None
