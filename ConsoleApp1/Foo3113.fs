namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3113 =
    | Foo of Foo3112
    | Bar

[<RequireQualifiedAccess>]
module Foo3113 =
    let foo: Foo3113 = Foo3113.Foo Foo3112.foo

    let tryGetFoo (foo: Foo3113) : Foo3112 option =
        match foo with
        | Foo3113.Foo foo -> Some foo
        | Foo3113.Bar -> None
