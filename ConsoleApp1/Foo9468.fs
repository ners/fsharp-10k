namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9468 =
    | Foo of Foo9467
    | Bar

[<RequireQualifiedAccess>]
module Foo9468 =
    let foo: Foo9468 = Foo9468.Foo Foo9467.foo

    let tryGetFoo (foo: Foo9468) : Foo9467 option =
        match foo with
        | Foo9468.Foo foo -> Some foo
        | Foo9468.Bar -> None
