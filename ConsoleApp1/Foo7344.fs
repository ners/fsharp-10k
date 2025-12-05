namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7344 =
    | Foo of Foo7343
    | Bar

[<RequireQualifiedAccess>]
module Foo7344 =
    let foo: Foo7344 = Foo7344.Foo Foo7343.foo

    let tryGetFoo (foo: Foo7344) : Foo7343 option =
        match foo with
        | Foo7344.Foo foo -> Some foo
        | Foo7344.Bar -> None
