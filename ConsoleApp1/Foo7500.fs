namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7500 =
    | Foo of Foo7499
    | Bar

[<RequireQualifiedAccess>]
module Foo7500 =
    let foo: Foo7500 = Foo7500.Foo Foo7499.foo

    let tryGetFoo (foo: Foo7500) : Foo7499 option =
        match foo with
        | Foo7500.Foo foo -> Some foo
        | Foo7500.Bar -> None
