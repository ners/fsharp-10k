namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7703 =
    | Foo of Foo7702
    | Bar

[<RequireQualifiedAccess>]
module Foo7703 =
    let foo: Foo7703 = Foo7703.Foo Foo7702.foo

    let tryGetFoo (foo: Foo7703) : Foo7702 option =
        match foo with
        | Foo7703.Foo foo -> Some foo
        | Foo7703.Bar -> None
