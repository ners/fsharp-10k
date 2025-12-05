namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9108 =
    | Foo of Foo9107
    | Bar

[<RequireQualifiedAccess>]
module Foo9108 =
    let foo: Foo9108 = Foo9108.Foo Foo9107.foo

    let tryGetFoo (foo: Foo9108) : Foo9107 option =
        match foo with
        | Foo9108.Foo foo -> Some foo
        | Foo9108.Bar -> None
