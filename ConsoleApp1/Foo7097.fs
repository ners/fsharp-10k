namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7097 =
    | Foo of Foo7096
    | Bar

[<RequireQualifiedAccess>]
module Foo7097 =
    let foo: Foo7097 = Foo7097.Foo Foo7096.foo

    let tryGetFoo (foo: Foo7097) : Foo7096 option =
        match foo with
        | Foo7097.Foo foo -> Some foo
        | Foo7097.Bar -> None
