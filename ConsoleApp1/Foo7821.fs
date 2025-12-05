namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7821 =
    | Foo of Foo7820
    | Bar

[<RequireQualifiedAccess>]
module Foo7821 =
    let foo: Foo7821 = Foo7821.Foo Foo7820.foo

    let tryGetFoo (foo: Foo7821) : Foo7820 option =
        match foo with
        | Foo7821.Foo foo -> Some foo
        | Foo7821.Bar -> None
