namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3457 =
    | Foo of Foo3456
    | Bar

[<RequireQualifiedAccess>]
module Foo3457 =
    let foo: Foo3457 = Foo3457.Foo Foo3456.foo

    let tryGetFoo (foo: Foo3457) : Foo3456 option =
        match foo with
        | Foo3457.Foo foo -> Some foo
        | Foo3457.Bar -> None
