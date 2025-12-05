namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3640 =
    | Foo of Foo3639
    | Bar

[<RequireQualifiedAccess>]
module Foo3640 =
    let foo: Foo3640 = Foo3640.Foo Foo3639.foo

    let tryGetFoo (foo: Foo3640) : Foo3639 option =
        match foo with
        | Foo3640.Foo foo -> Some foo
        | Foo3640.Bar -> None
