namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3688 =
    | Foo of Foo3687
    | Bar

[<RequireQualifiedAccess>]
module Foo3688 =
    let foo: Foo3688 = Foo3688.Foo Foo3687.foo

    let tryGetFoo (foo: Foo3688) : Foo3687 option =
        match foo with
        | Foo3688.Foo foo -> Some foo
        | Foo3688.Bar -> None
