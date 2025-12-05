namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3644 =
    | Foo of Foo3643
    | Bar

[<RequireQualifiedAccess>]
module Foo3644 =
    let foo: Foo3644 = Foo3644.Foo Foo3643.foo

    let tryGetFoo (foo: Foo3644) : Foo3643 option =
        match foo with
        | Foo3644.Foo foo -> Some foo
        | Foo3644.Bar -> None
