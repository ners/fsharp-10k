namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3811 =
    | Foo of Foo3810
    | Bar

[<RequireQualifiedAccess>]
module Foo3811 =
    let foo: Foo3811 = Foo3811.Foo Foo3810.foo

    let tryGetFoo (foo: Foo3811) : Foo3810 option =
        match foo with
        | Foo3811.Foo foo -> Some foo
        | Foo3811.Bar -> None
