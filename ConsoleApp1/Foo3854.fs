namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3854 =
    | Foo of Foo3853
    | Bar

[<RequireQualifiedAccess>]
module Foo3854 =
    let foo: Foo3854 = Foo3854.Foo Foo3853.foo

    let tryGetFoo (foo: Foo3854) : Foo3853 option =
        match foo with
        | Foo3854.Foo foo -> Some foo
        | Foo3854.Bar -> None
