namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3112 =
    | Foo of Foo3111
    | Bar

[<RequireQualifiedAccess>]
module Foo3112 =
    let foo: Foo3112 = Foo3112.Foo Foo3111.foo

    let tryGetFoo (foo: Foo3112) : Foo3111 option =
        match foo with
        | Foo3112.Foo foo -> Some foo
        | Foo3112.Bar -> None
