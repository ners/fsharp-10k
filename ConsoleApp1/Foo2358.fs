namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2358 =
    | Foo of Foo2357
    | Bar

[<RequireQualifiedAccess>]
module Foo2358 =
    let foo: Foo2358 = Foo2358.Foo Foo2357.foo

    let tryGetFoo (foo: Foo2358) : Foo2357 option =
        match foo with
        | Foo2358.Foo foo -> Some foo
        | Foo2358.Bar -> None
