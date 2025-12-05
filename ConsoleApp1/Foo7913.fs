namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7913 =
    | Foo of Foo7912
    | Bar

[<RequireQualifiedAccess>]
module Foo7913 =
    let foo: Foo7913 = Foo7913.Foo Foo7912.foo

    let tryGetFoo (foo: Foo7913) : Foo7912 option =
        match foo with
        | Foo7913.Foo foo -> Some foo
        | Foo7913.Bar -> None
