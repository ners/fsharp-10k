namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9320 =
    | Foo of Foo9319
    | Bar

[<RequireQualifiedAccess>]
module Foo9320 =
    let foo: Foo9320 = Foo9320.Foo Foo9319.foo

    let tryGetFoo (foo: Foo9320) : Foo9319 option =
        match foo with
        | Foo9320.Foo foo -> Some foo
        | Foo9320.Bar -> None
