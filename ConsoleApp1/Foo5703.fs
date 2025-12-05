namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5703 =
    | Foo of Foo5702
    | Bar

[<RequireQualifiedAccess>]
module Foo5703 =
    let foo: Foo5703 = Foo5703.Foo Foo5702.foo

    let tryGetFoo (foo: Foo5703) : Foo5702 option =
        match foo with
        | Foo5703.Foo foo -> Some foo
        | Foo5703.Bar -> None
