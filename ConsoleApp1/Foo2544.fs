namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2544 =
    | Foo of Foo2543
    | Bar

[<RequireQualifiedAccess>]
module Foo2544 =
    let foo: Foo2544 = Foo2544.Foo Foo2543.foo

    let tryGetFoo (foo: Foo2544) : Foo2543 option =
        match foo with
        | Foo2544.Foo foo -> Some foo
        | Foo2544.Bar -> None
