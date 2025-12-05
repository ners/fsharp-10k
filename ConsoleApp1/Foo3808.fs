namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3808 =
    | Foo of Foo3807
    | Bar

[<RequireQualifiedAccess>]
module Foo3808 =
    let foo: Foo3808 = Foo3808.Foo Foo3807.foo

    let tryGetFoo (foo: Foo3808) : Foo3807 option =
        match foo with
        | Foo3808.Foo foo -> Some foo
        | Foo3808.Bar -> None
