namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7069 =
    | Foo of Foo7068
    | Bar

[<RequireQualifiedAccess>]
module Foo7069 =
    let foo: Foo7069 = Foo7069.Foo Foo7068.foo

    let tryGetFoo (foo: Foo7069) : Foo7068 option =
        match foo with
        | Foo7069.Foo foo -> Some foo
        | Foo7069.Bar -> None
