namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9701 =
    | Foo of Foo9700
    | Bar

[<RequireQualifiedAccess>]
module Foo9701 =
    let foo: Foo9701 = Foo9701.Foo Foo9700.foo

    let tryGetFoo (foo: Foo9701) : Foo9700 option =
        match foo with
        | Foo9701.Foo foo -> Some foo
        | Foo9701.Bar -> None
