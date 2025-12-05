namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2624 =
    | Foo of Foo2623
    | Bar

[<RequireQualifiedAccess>]
module Foo2624 =
    let foo: Foo2624 = Foo2624.Foo Foo2623.foo

    let tryGetFoo (foo: Foo2624) : Foo2623 option =
        match foo with
        | Foo2624.Foo foo -> Some foo
        | Foo2624.Bar -> None
