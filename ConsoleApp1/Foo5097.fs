namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5097 =
    | Foo of Foo5096
    | Bar

[<RequireQualifiedAccess>]
module Foo5097 =
    let foo: Foo5097 = Foo5097.Foo Foo5096.foo

    let tryGetFoo (foo: Foo5097) : Foo5096 option =
        match foo with
        | Foo5097.Foo foo -> Some foo
        | Foo5097.Bar -> None
