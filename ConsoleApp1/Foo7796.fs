namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7796 =
    | Foo of Foo7795
    | Bar

[<RequireQualifiedAccess>]
module Foo7796 =
    let foo: Foo7796 = Foo7796.Foo Foo7795.foo

    let tryGetFoo (foo: Foo7796) : Foo7795 option =
        match foo with
        | Foo7796.Foo foo -> Some foo
        | Foo7796.Bar -> None
