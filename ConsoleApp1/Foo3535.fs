namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3535 =
    | Foo of Foo3534
    | Bar

[<RequireQualifiedAccess>]
module Foo3535 =
    let foo: Foo3535 = Foo3535.Foo Foo3534.foo

    let tryGetFoo (foo: Foo3535) : Foo3534 option =
        match foo with
        | Foo3535.Foo foo -> Some foo
        | Foo3535.Bar -> None
