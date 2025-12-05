namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2702 =
    | Foo of Foo2701
    | Bar

[<RequireQualifiedAccess>]
module Foo2702 =
    let foo: Foo2702 = Foo2702.Foo Foo2701.foo

    let tryGetFoo (foo: Foo2702) : Foo2701 option =
        match foo with
        | Foo2702.Foo foo -> Some foo
        | Foo2702.Bar -> None
