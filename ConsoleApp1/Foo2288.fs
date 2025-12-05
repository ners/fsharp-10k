namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2288 =
    | Foo of Foo2287
    | Bar

[<RequireQualifiedAccess>]
module Foo2288 =
    let foo: Foo2288 = Foo2288.Foo Foo2287.foo

    let tryGetFoo (foo: Foo2288) : Foo2287 option =
        match foo with
        | Foo2288.Foo foo -> Some foo
        | Foo2288.Bar -> None
