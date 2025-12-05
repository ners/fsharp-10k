namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7578 =
    | Foo of Foo7577
    | Bar

[<RequireQualifiedAccess>]
module Foo7578 =
    let foo: Foo7578 = Foo7578.Foo Foo7577.foo

    let tryGetFoo (foo: Foo7578) : Foo7577 option =
        match foo with
        | Foo7578.Foo foo -> Some foo
        | Foo7578.Bar -> None
