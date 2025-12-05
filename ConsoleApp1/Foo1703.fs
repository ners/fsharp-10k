namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1703 =
    | Foo of Foo1702
    | Bar

[<RequireQualifiedAccess>]
module Foo1703 =
    let foo: Foo1703 = Foo1703.Foo Foo1702.foo

    let tryGetFoo (foo: Foo1703) : Foo1702 option =
        match foo with
        | Foo1703.Foo foo -> Some foo
        | Foo1703.Bar -> None
