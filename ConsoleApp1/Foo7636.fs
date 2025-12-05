namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7636 =
    | Foo of Foo7635
    | Bar

[<RequireQualifiedAccess>]
module Foo7636 =
    let foo: Foo7636 = Foo7636.Foo Foo7635.foo

    let tryGetFoo (foo: Foo7636) : Foo7635 option =
        match foo with
        | Foo7636.Foo foo -> Some foo
        | Foo7636.Bar -> None
