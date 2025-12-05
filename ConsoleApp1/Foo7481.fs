namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7481 =
    | Foo of Foo7480
    | Bar

[<RequireQualifiedAccess>]
module Foo7481 =
    let foo: Foo7481 = Foo7481.Foo Foo7480.foo

    let tryGetFoo (foo: Foo7481) : Foo7480 option =
        match foo with
        | Foo7481.Foo foo -> Some foo
        | Foo7481.Bar -> None
