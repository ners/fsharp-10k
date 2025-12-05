namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo519 =
    | Foo of Foo518
    | Bar

[<RequireQualifiedAccess>]
module Foo519 =
    let foo: Foo519 = Foo519.Foo Foo518.foo

    let tryGetFoo (foo: Foo519) : Foo518 option =
        match foo with
        | Foo519.Foo foo -> Some foo
        | Foo519.Bar -> None
