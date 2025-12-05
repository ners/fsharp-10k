namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7193 =
    | Foo of Foo7192
    | Bar

[<RequireQualifiedAccess>]
module Foo7193 =
    let foo: Foo7193 = Foo7193.Foo Foo7192.foo

    let tryGetFoo (foo: Foo7193) : Foo7192 option =
        match foo with
        | Foo7193.Foo foo -> Some foo
        | Foo7193.Bar -> None
