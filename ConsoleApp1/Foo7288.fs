namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7288 =
    | Foo of Foo7287
    | Bar

[<RequireQualifiedAccess>]
module Foo7288 =
    let foo: Foo7288 = Foo7288.Foo Foo7287.foo

    let tryGetFoo (foo: Foo7288) : Foo7287 option =
        match foo with
        | Foo7288.Foo foo -> Some foo
        | Foo7288.Bar -> None
