namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7283 =
    | Foo of Foo7282
    | Bar

[<RequireQualifiedAccess>]
module Foo7283 =
    let foo: Foo7283 = Foo7283.Foo Foo7282.foo

    let tryGetFoo (foo: Foo7283) : Foo7282 option =
        match foo with
        | Foo7283.Foo foo -> Some foo
        | Foo7283.Bar -> None
