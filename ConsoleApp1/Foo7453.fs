namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7453 =
    | Foo of Foo7452
    | Bar

[<RequireQualifiedAccess>]
module Foo7453 =
    let foo: Foo7453 = Foo7453.Foo Foo7452.foo

    let tryGetFoo (foo: Foo7453) : Foo7452 option =
        match foo with
        | Foo7453.Foo foo -> Some foo
        | Foo7453.Bar -> None
