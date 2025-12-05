namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9441 =
    | Foo of Foo9440
    | Bar

[<RequireQualifiedAccess>]
module Foo9441 =
    let foo: Foo9441 = Foo9441.Foo Foo9440.foo

    let tryGetFoo (foo: Foo9441) : Foo9440 option =
        match foo with
        | Foo9441.Foo foo -> Some foo
        | Foo9441.Bar -> None
