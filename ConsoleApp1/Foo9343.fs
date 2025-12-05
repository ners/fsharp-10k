namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9343 =
    | Foo of Foo9342
    | Bar

[<RequireQualifiedAccess>]
module Foo9343 =
    let foo: Foo9343 = Foo9343.Foo Foo9342.foo

    let tryGetFoo (foo: Foo9343) : Foo9342 option =
        match foo with
        | Foo9343.Foo foo -> Some foo
        | Foo9343.Bar -> None
