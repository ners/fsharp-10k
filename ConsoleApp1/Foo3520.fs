namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3520 =
    | Foo of Foo3519
    | Bar

[<RequireQualifiedAccess>]
module Foo3520 =
    let foo: Foo3520 = Foo3520.Foo Foo3519.foo

    let tryGetFoo (foo: Foo3520) : Foo3519 option =
        match foo with
        | Foo3520.Foo foo -> Some foo
        | Foo3520.Bar -> None
