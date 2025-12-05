namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7071 =
    | Foo of Foo7070
    | Bar

[<RequireQualifiedAccess>]
module Foo7071 =
    let foo: Foo7071 = Foo7071.Foo Foo7070.foo

    let tryGetFoo (foo: Foo7071) : Foo7070 option =
        match foo with
        | Foo7071.Foo foo -> Some foo
        | Foo7071.Bar -> None
