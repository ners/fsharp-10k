namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3150 =
    | Foo of Foo3149
    | Bar

[<RequireQualifiedAccess>]
module Foo3150 =
    let foo: Foo3150 = Foo3150.Foo Foo3149.foo

    let tryGetFoo (foo: Foo3150) : Foo3149 option =
        match foo with
        | Foo3150.Foo foo -> Some foo
        | Foo3150.Bar -> None
