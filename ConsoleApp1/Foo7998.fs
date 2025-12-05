namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7998 =
    | Foo of Foo7997
    | Bar

[<RequireQualifiedAccess>]
module Foo7998 =
    let foo: Foo7998 = Foo7998.Foo Foo7997.foo

    let tryGetFoo (foo: Foo7998) : Foo7997 option =
        match foo with
        | Foo7998.Foo foo -> Some foo
        | Foo7998.Bar -> None
