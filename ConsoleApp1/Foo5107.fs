namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5107 =
    | Foo of Foo5106
    | Bar

[<RequireQualifiedAccess>]
module Foo5107 =
    let foo: Foo5107 = Foo5107.Foo Foo5106.foo

    let tryGetFoo (foo: Foo5107) : Foo5106 option =
        match foo with
        | Foo5107.Foo foo -> Some foo
        | Foo5107.Bar -> None
