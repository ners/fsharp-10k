namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2292 =
    | Foo of Foo2291
    | Bar

[<RequireQualifiedAccess>]
module Foo2292 =
    let foo: Foo2292 = Foo2292.Foo Foo2291.foo

    let tryGetFoo (foo: Foo2292) : Foo2291 option =
        match foo with
        | Foo2292.Foo foo -> Some foo
        | Foo2292.Bar -> None
