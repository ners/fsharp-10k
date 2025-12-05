namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3830 =
    | Foo of Foo3829
    | Bar

[<RequireQualifiedAccess>]
module Foo3830 =
    let foo: Foo3830 = Foo3830.Foo Foo3829.foo

    let tryGetFoo (foo: Foo3830) : Foo3829 option =
        match foo with
        | Foo3830.Foo foo -> Some foo
        | Foo3830.Bar -> None
