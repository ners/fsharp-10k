namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5098 =
    | Foo of Foo5097
    | Bar

[<RequireQualifiedAccess>]
module Foo5098 =
    let foo: Foo5098 = Foo5098.Foo Foo5097.foo

    let tryGetFoo (foo: Foo5098) : Foo5097 option =
        match foo with
        | Foo5098.Foo foo -> Some foo
        | Foo5098.Bar -> None
