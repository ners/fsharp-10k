namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo385 =
    | Foo of Foo384
    | Bar

[<RequireQualifiedAccess>]
module Foo385 =
    let foo: Foo385 = Foo385.Foo Foo384.foo

    let tryGetFoo (foo: Foo385) : Foo384 option =
        match foo with
        | Foo385.Foo foo -> Some foo
        | Foo385.Bar -> None
