namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7090 =
    | Foo of Foo7089
    | Bar

[<RequireQualifiedAccess>]
module Foo7090 =
    let foo: Foo7090 = Foo7090.Foo Foo7089.foo

    let tryGetFoo (foo: Foo7090) : Foo7089 option =
        match foo with
        | Foo7090.Foo foo -> Some foo
        | Foo7090.Bar -> None
