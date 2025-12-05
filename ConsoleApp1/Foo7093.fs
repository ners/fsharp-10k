namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7093 =
    | Foo of Foo7092
    | Bar

[<RequireQualifiedAccess>]
module Foo7093 =
    let foo: Foo7093 = Foo7093.Foo Foo7092.foo

    let tryGetFoo (foo: Foo7093) : Foo7092 option =
        match foo with
        | Foo7093.Foo foo -> Some foo
        | Foo7093.Bar -> None
