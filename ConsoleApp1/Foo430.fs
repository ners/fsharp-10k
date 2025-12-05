namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo430 =
    | Foo of Foo429
    | Bar

[<RequireQualifiedAccess>]
module Foo430 =
    let foo: Foo430 = Foo430.Foo Foo429.foo

    let tryGetFoo (foo: Foo430) : Foo429 option =
        match foo with
        | Foo430.Foo foo -> Some foo
        | Foo430.Bar -> None
