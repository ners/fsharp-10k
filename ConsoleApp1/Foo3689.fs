namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3689 =
    | Foo of Foo3688
    | Bar

[<RequireQualifiedAccess>]
module Foo3689 =
    let foo: Foo3689 = Foo3689.Foo Foo3688.foo

    let tryGetFoo (foo: Foo3689) : Foo3688 option =
        match foo with
        | Foo3689.Foo foo -> Some foo
        | Foo3689.Bar -> None
