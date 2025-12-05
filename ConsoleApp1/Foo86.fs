namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo86 =
    | Foo of Foo85
    | Bar

[<RequireQualifiedAccess>]
module Foo86 =
    let foo: Foo86 = Foo86.Foo Foo85.foo

    let tryGetFoo (foo: Foo86) : Foo85 option =
        match foo with
        | Foo86.Foo foo -> Some foo
        | Foo86.Bar -> None
