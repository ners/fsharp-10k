namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2359 =
    | Foo of Foo2358
    | Bar

[<RequireQualifiedAccess>]
module Foo2359 =
    let foo: Foo2359 = Foo2359.Foo Foo2358.foo

    let tryGetFoo (foo: Foo2359) : Foo2358 option =
        match foo with
        | Foo2359.Foo foo -> Some foo
        | Foo2359.Bar -> None
