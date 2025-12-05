namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3566 =
    | Foo of Foo3565
    | Bar

[<RequireQualifiedAccess>]
module Foo3566 =
    let foo: Foo3566 = Foo3566.Foo Foo3565.foo

    let tryGetFoo (foo: Foo3566) : Foo3565 option =
        match foo with
        | Foo3566.Foo foo -> Some foo
        | Foo3566.Bar -> None
