namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7128 =
    | Foo of Foo7127
    | Bar

[<RequireQualifiedAccess>]
module Foo7128 =
    let foo: Foo7128 = Foo7128.Foo Foo7127.foo

    let tryGetFoo (foo: Foo7128) : Foo7127 option =
        match foo with
        | Foo7128.Foo foo -> Some foo
        | Foo7128.Bar -> None
