namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2293 =
    | Foo of Foo2292
    | Bar

[<RequireQualifiedAccess>]
module Foo2293 =
    let foo: Foo2293 = Foo2293.Foo Foo2292.foo

    let tryGetFoo (foo: Foo2293) : Foo2292 option =
        match foo with
        | Foo2293.Foo foo -> Some foo
        | Foo2293.Bar -> None
