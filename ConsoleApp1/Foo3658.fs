namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3658 =
    | Foo of Foo3657
    | Bar

[<RequireQualifiedAccess>]
module Foo3658 =
    let foo: Foo3658 = Foo3658.Foo Foo3657.foo

    let tryGetFoo (foo: Foo3658) : Foo3657 option =
        match foo with
        | Foo3658.Foo foo -> Some foo
        | Foo3658.Bar -> None
