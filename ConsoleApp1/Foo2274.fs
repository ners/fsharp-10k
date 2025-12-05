namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2274 =
    | Foo of Foo2273
    | Bar

[<RequireQualifiedAccess>]
module Foo2274 =
    let foo: Foo2274 = Foo2274.Foo Foo2273.foo

    let tryGetFoo (foo: Foo2274) : Foo2273 option =
        match foo with
        | Foo2274.Foo foo -> Some foo
        | Foo2274.Bar -> None
