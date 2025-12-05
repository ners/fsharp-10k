namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7847 =
    | Foo of Foo7846
    | Bar

[<RequireQualifiedAccess>]
module Foo7847 =
    let foo: Foo7847 = Foo7847.Foo Foo7846.foo

    let tryGetFoo (foo: Foo7847) : Foo7846 option =
        match foo with
        | Foo7847.Foo foo -> Some foo
        | Foo7847.Bar -> None
