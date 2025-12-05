namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7954 =
    | Foo of Foo7953
    | Bar

[<RequireQualifiedAccess>]
module Foo7954 =
    let foo: Foo7954 = Foo7954.Foo Foo7953.foo

    let tryGetFoo (foo: Foo7954) : Foo7953 option =
        match foo with
        | Foo7954.Foo foo -> Some foo
        | Foo7954.Bar -> None
