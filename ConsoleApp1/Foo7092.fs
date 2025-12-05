namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7092 =
    | Foo of Foo7091
    | Bar

[<RequireQualifiedAccess>]
module Foo7092 =
    let foo: Foo7092 = Foo7092.Foo Foo7091.foo

    let tryGetFoo (foo: Foo7092) : Foo7091 option =
        match foo with
        | Foo7092.Foo foo -> Some foo
        | Foo7092.Bar -> None
