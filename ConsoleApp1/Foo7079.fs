namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7079 =
    | Foo of Foo7078
    | Bar

[<RequireQualifiedAccess>]
module Foo7079 =
    let foo: Foo7079 = Foo7079.Foo Foo7078.foo

    let tryGetFoo (foo: Foo7079) : Foo7078 option =
        match foo with
        | Foo7079.Foo foo -> Some foo
        | Foo7079.Bar -> None
