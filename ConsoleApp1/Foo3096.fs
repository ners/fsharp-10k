namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3096 =
    | Foo of Foo3095
    | Bar

[<RequireQualifiedAccess>]
module Foo3096 =
    let foo: Foo3096 = Foo3096.Foo Foo3095.foo

    let tryGetFoo (foo: Foo3096) : Foo3095 option =
        match foo with
        | Foo3096.Foo foo -> Some foo
        | Foo3096.Bar -> None
