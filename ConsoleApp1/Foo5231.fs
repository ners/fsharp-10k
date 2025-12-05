namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5231 =
    | Foo of Foo5230
    | Bar

[<RequireQualifiedAccess>]
module Foo5231 =
    let foo: Foo5231 = Foo5231.Foo Foo5230.foo

    let tryGetFoo (foo: Foo5231) : Foo5230 option =
        match foo with
        | Foo5231.Foo foo -> Some foo
        | Foo5231.Bar -> None
