namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7637 =
    | Foo of Foo7636
    | Bar

[<RequireQualifiedAccess>]
module Foo7637 =
    let foo: Foo7637 = Foo7637.Foo Foo7636.foo

    let tryGetFoo (foo: Foo7637) : Foo7636 option =
        match foo with
        | Foo7637.Foo foo -> Some foo
        | Foo7637.Bar -> None
