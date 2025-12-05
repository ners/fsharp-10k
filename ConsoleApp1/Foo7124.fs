namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7124 =
    | Foo of Foo7123
    | Bar

[<RequireQualifiedAccess>]
module Foo7124 =
    let foo: Foo7124 = Foo7124.Foo Foo7123.foo

    let tryGetFoo (foo: Foo7124) : Foo7123 option =
        match foo with
        | Foo7124.Foo foo -> Some foo
        | Foo7124.Bar -> None
