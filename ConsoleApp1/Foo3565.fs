namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3565 =
    | Foo of Foo3564
    | Bar

[<RequireQualifiedAccess>]
module Foo3565 =
    let foo: Foo3565 = Foo3565.Foo Foo3564.foo

    let tryGetFoo (foo: Foo3565) : Foo3564 option =
        match foo with
        | Foo3565.Foo foo -> Some foo
        | Foo3565.Bar -> None
