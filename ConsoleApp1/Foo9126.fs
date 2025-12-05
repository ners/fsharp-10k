namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9126 =
    | Foo of Foo9125
    | Bar

[<RequireQualifiedAccess>]
module Foo9126 =
    let foo: Foo9126 = Foo9126.Foo Foo9125.foo

    let tryGetFoo (foo: Foo9126) : Foo9125 option =
        match foo with
        | Foo9126.Foo foo -> Some foo
        | Foo9126.Bar -> None
