namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3801 =
    | Foo of Foo3800
    | Bar

[<RequireQualifiedAccess>]
module Foo3801 =
    let foo: Foo3801 = Foo3801.Foo Foo3800.foo

    let tryGetFoo (foo: Foo3801) : Foo3800 option =
        match foo with
        | Foo3801.Foo foo -> Some foo
        | Foo3801.Bar -> None
