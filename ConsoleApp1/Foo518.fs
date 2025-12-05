namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo518 =
    | Foo of Foo517
    | Bar

[<RequireQualifiedAccess>]
module Foo518 =
    let foo: Foo518 = Foo518.Foo Foo517.foo

    let tryGetFoo (foo: Foo518) : Foo517 option =
        match foo with
        | Foo518.Foo foo -> Some foo
        | Foo518.Bar -> None
