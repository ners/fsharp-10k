namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3389 =
    | Foo of Foo3388
    | Bar

[<RequireQualifiedAccess>]
module Foo3389 =
    let foo: Foo3389 = Foo3389.Foo Foo3388.foo

    let tryGetFoo (foo: Foo3389) : Foo3388 option =
        match foo with
        | Foo3389.Foo foo -> Some foo
        | Foo3389.Bar -> None
