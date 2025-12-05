namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3433 =
    | Foo of Foo3432
    | Bar

[<RequireQualifiedAccess>]
module Foo3433 =
    let foo: Foo3433 = Foo3433.Foo Foo3432.foo

    let tryGetFoo (foo: Foo3433) : Foo3432 option =
        match foo with
        | Foo3433.Foo foo -> Some foo
        | Foo3433.Bar -> None
