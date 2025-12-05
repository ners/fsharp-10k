namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7997 =
    | Foo of Foo7996
    | Bar

[<RequireQualifiedAccess>]
module Foo7997 =
    let foo: Foo7997 = Foo7997.Foo Foo7996.foo

    let tryGetFoo (foo: Foo7997) : Foo7996 option =
        match foo with
        | Foo7997.Foo foo -> Some foo
        | Foo7997.Bar -> None
