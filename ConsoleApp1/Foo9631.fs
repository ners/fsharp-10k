namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9631 =
    | Foo of Foo9630
    | Bar

[<RequireQualifiedAccess>]
module Foo9631 =
    let foo: Foo9631 = Foo9631.Foo Foo9630.foo

    let tryGetFoo (foo: Foo9631) : Foo9630 option =
        match foo with
        | Foo9631.Foo foo -> Some foo
        | Foo9631.Bar -> None
