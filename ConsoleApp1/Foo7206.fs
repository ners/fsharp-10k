namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7206 =
    | Foo of Foo7205
    | Bar

[<RequireQualifiedAccess>]
module Foo7206 =
    let foo: Foo7206 = Foo7206.Foo Foo7205.foo

    let tryGetFoo (foo: Foo7206) : Foo7205 option =
        match foo with
        | Foo7206.Foo foo -> Some foo
        | Foo7206.Bar -> None
