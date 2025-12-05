namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9703 =
    | Foo of Foo9702
    | Bar

[<RequireQualifiedAccess>]
module Foo9703 =
    let foo: Foo9703 = Foo9703.Foo Foo9702.foo

    let tryGetFoo (foo: Foo9703) : Foo9702 option =
        match foo with
        | Foo9703.Foo foo -> Some foo
        | Foo9703.Bar -> None
