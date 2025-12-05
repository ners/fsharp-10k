namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3458 =
    | Foo of Foo3457
    | Bar

[<RequireQualifiedAccess>]
module Foo3458 =
    let foo: Foo3458 = Foo3458.Foo Foo3457.foo

    let tryGetFoo (foo: Foo3458) : Foo3457 option =
        match foo with
        | Foo3458.Foo foo -> Some foo
        | Foo3458.Bar -> None
