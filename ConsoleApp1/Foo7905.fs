namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7905 =
    | Foo of Foo7904
    | Bar

[<RequireQualifiedAccess>]
module Foo7905 =
    let foo: Foo7905 = Foo7905.Foo Foo7904.foo

    let tryGetFoo (foo: Foo7905) : Foo7904 option =
        match foo with
        | Foo7905.Foo foo -> Some foo
        | Foo7905.Bar -> None
