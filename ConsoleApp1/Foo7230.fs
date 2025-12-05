namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7230 =
    | Foo of Foo7229
    | Bar

[<RequireQualifiedAccess>]
module Foo7230 =
    let foo: Foo7230 = Foo7230.Foo Foo7229.foo

    let tryGetFoo (foo: Foo7230) : Foo7229 option =
        match foo with
        | Foo7230.Foo foo -> Some foo
        | Foo7230.Bar -> None
