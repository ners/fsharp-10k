namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3504 =
    | Foo of Foo3503
    | Bar

[<RequireQualifiedAccess>]
module Foo3504 =
    let foo: Foo3504 = Foo3504.Foo Foo3503.foo

    let tryGetFoo (foo: Foo3504) : Foo3503 option =
        match foo with
        | Foo3504.Foo foo -> Some foo
        | Foo3504.Bar -> None
