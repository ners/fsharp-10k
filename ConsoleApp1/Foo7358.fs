namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7358 =
    | Foo of Foo7357
    | Bar

[<RequireQualifiedAccess>]
module Foo7358 =
    let foo: Foo7358 = Foo7358.Foo Foo7357.foo

    let tryGetFoo (foo: Foo7358) : Foo7357 option =
        match foo with
        | Foo7358.Foo foo -> Some foo
        | Foo7358.Bar -> None
