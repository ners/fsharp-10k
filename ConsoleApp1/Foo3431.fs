namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3431 =
    | Foo of Foo3430
    | Bar

[<RequireQualifiedAccess>]
module Foo3431 =
    let foo: Foo3431 = Foo3431.Foo Foo3430.foo

    let tryGetFoo (foo: Foo3431) : Foo3430 option =
        match foo with
        | Foo3431.Foo foo -> Some foo
        | Foo3431.Bar -> None
