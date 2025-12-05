namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3636 =
    | Foo of Foo3635
    | Bar

[<RequireQualifiedAccess>]
module Foo3636 =
    let foo: Foo3636 = Foo3636.Foo Foo3635.foo

    let tryGetFoo (foo: Foo3636) : Foo3635 option =
        match foo with
        | Foo3636.Foo foo -> Some foo
        | Foo3636.Bar -> None
