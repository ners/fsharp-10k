namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7053 =
    | Foo of Foo7052
    | Bar

[<RequireQualifiedAccess>]
module Foo7053 =
    let foo: Foo7053 = Foo7053.Foo Foo7052.foo

    let tryGetFoo (foo: Foo7053) : Foo7052 option =
        match foo with
        | Foo7053.Foo foo -> Some foo
        | Foo7053.Bar -> None
