namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3491 =
    | Foo of Foo3490
    | Bar

[<RequireQualifiedAccess>]
module Foo3491 =
    let foo: Foo3491 = Foo3491.Foo Foo3490.foo

    let tryGetFoo (foo: Foo3491) : Foo3490 option =
        match foo with
        | Foo3491.Foo foo -> Some foo
        | Foo3491.Bar -> None
