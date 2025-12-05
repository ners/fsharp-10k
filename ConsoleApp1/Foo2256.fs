namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2256 =
    | Foo of Foo2255
    | Bar

[<RequireQualifiedAccess>]
module Foo2256 =
    let foo: Foo2256 = Foo2256.Foo Foo2255.foo

    let tryGetFoo (foo: Foo2256) : Foo2255 option =
        match foo with
        | Foo2256.Foo foo -> Some foo
        | Foo2256.Bar -> None
