namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2491 =
    | Foo of Foo2490
    | Bar

[<RequireQualifiedAccess>]
module Foo2491 =
    let foo: Foo2491 = Foo2491.Foo Foo2490.foo

    let tryGetFoo (foo: Foo2491) : Foo2490 option =
        match foo with
        | Foo2491.Foo foo -> Some foo
        | Foo2491.Bar -> None
