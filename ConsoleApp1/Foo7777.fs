namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7777 =
    | Foo of Foo7776
    | Bar

[<RequireQualifiedAccess>]
module Foo7777 =
    let foo: Foo7777 = Foo7777.Foo Foo7776.foo

    let tryGetFoo (foo: Foo7777) : Foo7776 option =
        match foo with
        | Foo7777.Foo foo -> Some foo
        | Foo7777.Bar -> None
