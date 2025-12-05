namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9598 =
    | Foo of Foo9597
    | Bar

[<RequireQualifiedAccess>]
module Foo9598 =
    let foo: Foo9598 = Foo9598.Foo Foo9597.foo

    let tryGetFoo (foo: Foo9598) : Foo9597 option =
        match foo with
        | Foo9598.Foo foo -> Some foo
        | Foo9598.Bar -> None
