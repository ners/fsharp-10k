namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3553 =
    | Foo of Foo3552
    | Bar

[<RequireQualifiedAccess>]
module Foo3553 =
    let foo: Foo3553 = Foo3553.Foo Foo3552.foo

    let tryGetFoo (foo: Foo3553) : Foo3552 option =
        match foo with
        | Foo3553.Foo foo -> Some foo
        | Foo3553.Bar -> None
