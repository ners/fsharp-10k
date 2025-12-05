namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3572 =
    | Foo of Foo3571
    | Bar

[<RequireQualifiedAccess>]
module Foo3572 =
    let foo: Foo3572 = Foo3572.Foo Foo3571.foo

    let tryGetFoo (foo: Foo3572) : Foo3571 option =
        match foo with
        | Foo3572.Foo foo -> Some foo
        | Foo3572.Bar -> None
