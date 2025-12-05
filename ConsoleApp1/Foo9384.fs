namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9384 =
    | Foo of Foo9383
    | Bar

[<RequireQualifiedAccess>]
module Foo9384 =
    let foo: Foo9384 = Foo9384.Foo Foo9383.foo

    let tryGetFoo (foo: Foo9384) : Foo9383 option =
        match foo with
        | Foo9384.Foo foo -> Some foo
        | Foo9384.Bar -> None
