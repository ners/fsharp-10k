namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3430 =
    | Foo of Foo3429
    | Bar

[<RequireQualifiedAccess>]
module Foo3430 =
    let foo: Foo3430 = Foo3430.Foo Foo3429.foo

    let tryGetFoo (foo: Foo3430) : Foo3429 option =
        match foo with
        | Foo3430.Foo foo -> Some foo
        | Foo3430.Bar -> None
