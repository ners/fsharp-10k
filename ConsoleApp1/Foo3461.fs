namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3461 =
    | Foo of Foo3460
    | Bar

[<RequireQualifiedAccess>]
module Foo3461 =
    let foo: Foo3461 = Foo3461.Foo Foo3460.foo

    let tryGetFoo (foo: Foo3461) : Foo3460 option =
        match foo with
        | Foo3461.Foo foo -> Some foo
        | Foo3461.Bar -> None
