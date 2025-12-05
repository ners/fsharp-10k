namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7454 =
    | Foo of Foo7453
    | Bar

[<RequireQualifiedAccess>]
module Foo7454 =
    let foo: Foo7454 = Foo7454.Foo Foo7453.foo

    let tryGetFoo (foo: Foo7454) : Foo7453 option =
        match foo with
        | Foo7454.Foo foo -> Some foo
        | Foo7454.Bar -> None
