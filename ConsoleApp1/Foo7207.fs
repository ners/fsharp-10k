namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7207 =
    | Foo of Foo7206
    | Bar

[<RequireQualifiedAccess>]
module Foo7207 =
    let foo: Foo7207 = Foo7207.Foo Foo7206.foo

    let tryGetFoo (foo: Foo7207) : Foo7206 option =
        match foo with
        | Foo7207.Foo foo -> Some foo
        | Foo7207.Bar -> None
