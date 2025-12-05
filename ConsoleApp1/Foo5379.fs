namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5379 =
    | Foo of Foo5378
    | Bar

[<RequireQualifiedAccess>]
module Foo5379 =
    let foo: Foo5379 = Foo5379.Foo Foo5378.foo

    let tryGetFoo (foo: Foo5379) : Foo5378 option =
        match foo with
        | Foo5379.Foo foo -> Some foo
        | Foo5379.Bar -> None
