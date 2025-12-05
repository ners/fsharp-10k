namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7402 =
    | Foo of Foo7401
    | Bar

[<RequireQualifiedAccess>]
module Foo7402 =
    let foo: Foo7402 = Foo7402.Foo Foo7401.foo

    let tryGetFoo (foo: Foo7402) : Foo7401 option =
        match foo with
        | Foo7402.Foo foo -> Some foo
        | Foo7402.Bar -> None
