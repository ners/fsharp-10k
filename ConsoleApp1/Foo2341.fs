namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2341 =
    | Foo of Foo2340
    | Bar

[<RequireQualifiedAccess>]
module Foo2341 =
    let foo: Foo2341 = Foo2341.Foo Foo2340.foo

    let tryGetFoo (foo: Foo2341) : Foo2340 option =
        match foo with
        | Foo2341.Foo foo -> Some foo
        | Foo2341.Bar -> None
