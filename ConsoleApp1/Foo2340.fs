namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2340 =
    | Foo of Foo2339
    | Bar

[<RequireQualifiedAccess>]
module Foo2340 =
    let foo: Foo2340 = Foo2340.Foo Foo2339.foo

    let tryGetFoo (foo: Foo2340) : Foo2339 option =
        match foo with
        | Foo2340.Foo foo -> Some foo
        | Foo2340.Bar -> None
