namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7263 =
    | Foo of Foo7262
    | Bar

[<RequireQualifiedAccess>]
module Foo7263 =
    let foo: Foo7263 = Foo7263.Foo Foo7262.foo

    let tryGetFoo (foo: Foo7263) : Foo7262 option =
        match foo with
        | Foo7263.Foo foo -> Some foo
        | Foo7263.Bar -> None
