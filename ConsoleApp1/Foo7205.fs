namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7205 =
    | Foo of Foo7204
    | Bar

[<RequireQualifiedAccess>]
module Foo7205 =
    let foo: Foo7205 = Foo7205.Foo Foo7204.foo

    let tryGetFoo (foo: Foo7205) : Foo7204 option =
        match foo with
        | Foo7205.Foo foo -> Some foo
        | Foo7205.Bar -> None
