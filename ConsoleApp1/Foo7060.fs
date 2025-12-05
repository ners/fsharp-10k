namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7060 =
    | Foo of Foo7059
    | Bar

[<RequireQualifiedAccess>]
module Foo7060 =
    let foo: Foo7060 = Foo7060.Foo Foo7059.foo

    let tryGetFoo (foo: Foo7060) : Foo7059 option =
        match foo with
        | Foo7060.Foo foo -> Some foo
        | Foo7060.Bar -> None
