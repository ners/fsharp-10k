namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo497 =
    | Foo of Foo496
    | Bar

[<RequireQualifiedAccess>]
module Foo497 =
    let foo: Foo497 = Foo497.Foo Foo496.foo

    let tryGetFoo (foo: Foo497) : Foo496 option =
        match foo with
        | Foo497.Foo foo -> Some foo
        | Foo497.Bar -> None
