namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5070 =
    | Foo of Foo5069
    | Bar

[<RequireQualifiedAccess>]
module Foo5070 =
    let foo: Foo5070 = Foo5070.Foo Foo5069.foo

    let tryGetFoo (foo: Foo5070) : Foo5069 option =
        match foo with
        | Foo5070.Foo foo -> Some foo
        | Foo5070.Bar -> None
