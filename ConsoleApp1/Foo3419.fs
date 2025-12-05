namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3419 =
    | Foo of Foo3418
    | Bar

[<RequireQualifiedAccess>]
module Foo3419 =
    let foo: Foo3419 = Foo3419.Foo Foo3418.foo

    let tryGetFoo (foo: Foo3419) : Foo3418 option =
        match foo with
        | Foo3419.Foo foo -> Some foo
        | Foo3419.Bar -> None
