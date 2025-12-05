namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3543 =
    | Foo of Foo3542
    | Bar

[<RequireQualifiedAccess>]
module Foo3543 =
    let foo: Foo3543 = Foo3543.Foo Foo3542.foo

    let tryGetFoo (foo: Foo3543) : Foo3542 option =
        match foo with
        | Foo3543.Foo foo -> Some foo
        | Foo3543.Bar -> None
