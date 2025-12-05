namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7554 =
    | Foo of Foo7553
    | Bar

[<RequireQualifiedAccess>]
module Foo7554 =
    let foo: Foo7554 = Foo7554.Foo Foo7553.foo

    let tryGetFoo (foo: Foo7554) : Foo7553 option =
        match foo with
        | Foo7554.Foo foo -> Some foo
        | Foo7554.Bar -> None
