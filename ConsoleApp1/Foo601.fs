namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo601 =
    | Foo of Foo600
    | Bar

[<RequireQualifiedAccess>]
module Foo601 =
    let foo: Foo601 = Foo601.Foo Foo600.foo

    let tryGetFoo (foo: Foo601) : Foo600 option =
        match foo with
        | Foo601.Foo foo -> Some foo
        | Foo601.Bar -> None
