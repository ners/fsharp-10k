namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9657 =
    | Foo of Foo9656
    | Bar

[<RequireQualifiedAccess>]
module Foo9657 =
    let foo: Foo9657 = Foo9657.Foo Foo9656.foo

    let tryGetFoo (foo: Foo9657) : Foo9656 option =
        match foo with
        | Foo9657.Foo foo -> Some foo
        | Foo9657.Bar -> None
