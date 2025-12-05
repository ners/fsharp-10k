namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7029 =
    | Foo of Foo7028
    | Bar

[<RequireQualifiedAccess>]
module Foo7029 =
    let foo: Foo7029 = Foo7029.Foo Foo7028.foo

    let tryGetFoo (foo: Foo7029) : Foo7028 option =
        match foo with
        | Foo7029.Foo foo -> Some foo
        | Foo7029.Bar -> None
