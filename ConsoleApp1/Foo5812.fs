namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5812 =
    | Foo of Foo5811
    | Bar

[<RequireQualifiedAccess>]
module Foo5812 =
    let foo: Foo5812 = Foo5812.Foo Foo5811.foo

    let tryGetFoo (foo: Foo5812) : Foo5811 option =
        match foo with
        | Foo5812.Foo foo -> Some foo
        | Foo5812.Bar -> None
