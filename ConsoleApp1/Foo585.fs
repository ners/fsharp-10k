namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo585 =
    | Foo of Foo584
    | Bar

[<RequireQualifiedAccess>]
module Foo585 =
    let foo: Foo585 = Foo585.Foo Foo584.foo

    let tryGetFoo (foo: Foo585) : Foo584 option =
        match foo with
        | Foo585.Foo foo -> Some foo
        | Foo585.Bar -> None
