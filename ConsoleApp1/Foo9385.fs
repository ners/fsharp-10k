namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9385 =
    | Foo of Foo9384
    | Bar

[<RequireQualifiedAccess>]
module Foo9385 =
    let foo: Foo9385 = Foo9385.Foo Foo9384.foo

    let tryGetFoo (foo: Foo9385) : Foo9384 option =
        match foo with
        | Foo9385.Foo foo -> Some foo
        | Foo9385.Bar -> None
