namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7188 =
    | Foo of Foo7187
    | Bar

[<RequireQualifiedAccess>]
module Foo7188 =
    let foo: Foo7188 = Foo7188.Foo Foo7187.foo

    let tryGetFoo (foo: Foo7188) : Foo7187 option =
        match foo with
        | Foo7188.Foo foo -> Some foo
        | Foo7188.Bar -> None
