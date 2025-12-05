namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2231 =
    | Foo of Foo2230
    | Bar

[<RequireQualifiedAccess>]
module Foo2231 =
    let foo: Foo2231 = Foo2231.Foo Foo2230.foo

    let tryGetFoo (foo: Foo2231) : Foo2230 option =
        match foo with
        | Foo2231.Foo foo -> Some foo
        | Foo2231.Bar -> None
