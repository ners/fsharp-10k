namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2579 =
    | Foo of Foo2578
    | Bar

[<RequireQualifiedAccess>]
module Foo2579 =
    let foo: Foo2579 = Foo2579.Foo Foo2578.foo

    let tryGetFoo (foo: Foo2579) : Foo2578 option =
        match foo with
        | Foo2579.Foo foo -> Some foo
        | Foo2579.Bar -> None
