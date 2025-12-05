namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3339 =
    | Foo of Foo3338
    | Bar

[<RequireQualifiedAccess>]
module Foo3339 =
    let foo: Foo3339 = Foo3339.Foo Foo3338.foo

    let tryGetFoo (foo: Foo3339) : Foo3338 option =
        match foo with
        | Foo3339.Foo foo -> Some foo
        | Foo3339.Bar -> None
