namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3700 =
    | Foo of Foo3699
    | Bar

[<RequireQualifiedAccess>]
module Foo3700 =
    let foo: Foo3700 = Foo3700.Foo Foo3699.foo

    let tryGetFoo (foo: Foo3700) : Foo3699 option =
        match foo with
        | Foo3700.Foo foo -> Some foo
        | Foo3700.Bar -> None
