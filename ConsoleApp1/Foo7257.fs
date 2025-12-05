namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7257 =
    | Foo of Foo7256
    | Bar

[<RequireQualifiedAccess>]
module Foo7257 =
    let foo: Foo7257 = Foo7257.Foo Foo7256.foo

    let tryGetFoo (foo: Foo7257) : Foo7256 option =
        match foo with
        | Foo7257.Foo foo -> Some foo
        | Foo7257.Bar -> None
