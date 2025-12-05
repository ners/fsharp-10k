namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7591 =
    | Foo of Foo7590
    | Bar

[<RequireQualifiedAccess>]
module Foo7591 =
    let foo: Foo7591 = Foo7591.Foo Foo7590.foo

    let tryGetFoo (foo: Foo7591) : Foo7590 option =
        match foo with
        | Foo7591.Foo foo -> Some foo
        | Foo7591.Bar -> None
