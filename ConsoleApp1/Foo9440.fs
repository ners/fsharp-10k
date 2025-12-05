namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9440 =
    | Foo of Foo9439
    | Bar

[<RequireQualifiedAccess>]
module Foo9440 =
    let foo: Foo9440 = Foo9440.Foo Foo9439.foo

    let tryGetFoo (foo: Foo9440) : Foo9439 option =
        match foo with
        | Foo9440.Foo foo -> Some foo
        | Foo9440.Bar -> None
