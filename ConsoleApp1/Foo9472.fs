namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9472 =
    | Foo of Foo9471
    | Bar

[<RequireQualifiedAccess>]
module Foo9472 =
    let foo: Foo9472 = Foo9472.Foo Foo9471.foo

    let tryGetFoo (foo: Foo9472) : Foo9471 option =
        match foo with
        | Foo9472.Foo foo -> Some foo
        | Foo9472.Bar -> None
