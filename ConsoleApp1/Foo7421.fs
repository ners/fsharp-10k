namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7421 =
    | Foo of Foo7420
    | Bar

[<RequireQualifiedAccess>]
module Foo7421 =
    let foo: Foo7421 = Foo7421.Foo Foo7420.foo

    let tryGetFoo (foo: Foo7421) : Foo7420 option =
        match foo with
        | Foo7421.Foo foo -> Some foo
        | Foo7421.Bar -> None
