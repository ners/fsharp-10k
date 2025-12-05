namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3531 =
    | Foo of Foo3530
    | Bar

[<RequireQualifiedAccess>]
module Foo3531 =
    let foo: Foo3531 = Foo3531.Foo Foo3530.foo

    let tryGetFoo (foo: Foo3531) : Foo3530 option =
        match foo with
        | Foo3531.Foo foo -> Some foo
        | Foo3531.Bar -> None
