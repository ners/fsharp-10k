namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9599 =
    | Foo of Foo9598
    | Bar

[<RequireQualifiedAccess>]
module Foo9599 =
    let foo: Foo9599 = Foo9599.Foo Foo9598.foo

    let tryGetFoo (foo: Foo9599) : Foo9598 option =
        match foo with
        | Foo9599.Foo foo -> Some foo
        | Foo9599.Bar -> None
