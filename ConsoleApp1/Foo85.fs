namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo85 =
    | Foo of Foo84
    | Bar

[<RequireQualifiedAccess>]
module Foo85 =
    let foo: Foo85 = Foo85.Foo Foo84.foo

    let tryGetFoo (foo: Foo85) : Foo84 option =
        match foo with
        | Foo85.Foo foo -> Some foo
        | Foo85.Bar -> None
