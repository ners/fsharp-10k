namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3338 =
    | Foo of Foo3337
    | Bar

[<RequireQualifiedAccess>]
module Foo3338 =
    let foo: Foo3338 = Foo3338.Foo Foo3337.foo

    let tryGetFoo (foo: Foo3338) : Foo3337 option =
        match foo with
        | Foo3338.Foo foo -> Some foo
        | Foo3338.Bar -> None
