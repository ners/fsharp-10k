namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1702 =
    | Foo of Foo1701
    | Bar

[<RequireQualifiedAccess>]
module Foo1702 =
    let foo: Foo1702 = Foo1702.Foo Foo1701.foo

    let tryGetFoo (foo: Foo1702) : Foo1701 option =
        match foo with
        | Foo1702.Foo foo -> Some foo
        | Foo1702.Bar -> None
