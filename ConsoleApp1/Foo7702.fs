namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7702 =
    | Foo of Foo7701
    | Bar

[<RequireQualifiedAccess>]
module Foo7702 =
    let foo: Foo7702 = Foo7702.Foo Foo7701.foo

    let tryGetFoo (foo: Foo7702) : Foo7701 option =
        match foo with
        | Foo7702.Foo foo -> Some foo
        | Foo7702.Bar -> None
