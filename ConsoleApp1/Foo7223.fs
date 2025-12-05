namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7223 =
    | Foo of Foo7222
    | Bar

[<RequireQualifiedAccess>]
module Foo7223 =
    let foo: Foo7223 = Foo7223.Foo Foo7222.foo

    let tryGetFoo (foo: Foo7223) : Foo7222 option =
        match foo with
        | Foo7223.Foo foo -> Some foo
        | Foo7223.Bar -> None
