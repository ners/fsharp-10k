namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7449 =
    | Foo of Foo7448
    | Bar

[<RequireQualifiedAccess>]
module Foo7449 =
    let foo: Foo7449 = Foo7449.Foo Foo7448.foo

    let tryGetFoo (foo: Foo7449) : Foo7448 option =
        match foo with
        | Foo7449.Foo foo -> Some foo
        | Foo7449.Bar -> None
