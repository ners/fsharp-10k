namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9580 =
    | Foo of Foo9579
    | Bar

[<RequireQualifiedAccess>]
module Foo9580 =
    let foo: Foo9580 = Foo9580.Foo Foo9579.foo

    let tryGetFoo (foo: Foo9580) : Foo9579 option =
        match foo with
        | Foo9580.Foo foo -> Some foo
        | Foo9580.Bar -> None
