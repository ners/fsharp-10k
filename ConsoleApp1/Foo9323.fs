namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9323 =
    | Foo of Foo9322
    | Bar

[<RequireQualifiedAccess>]
module Foo9323 =
    let foo: Foo9323 = Foo9323.Foo Foo9322.foo

    let tryGetFoo (foo: Foo9323) : Foo9322 option =
        match foo with
        | Foo9323.Foo foo -> Some foo
        | Foo9323.Bar -> None
