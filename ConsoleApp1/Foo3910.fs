namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3910 =
    | Foo of Foo3909
    | Bar

[<RequireQualifiedAccess>]
module Foo3910 =
    let foo: Foo3910 = Foo3910.Foo Foo3909.foo

    let tryGetFoo (foo: Foo3910) : Foo3909 option =
        match foo with
        | Foo3910.Foo foo -> Some foo
        | Foo3910.Bar -> None
