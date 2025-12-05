namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7072 =
    | Foo of Foo7071
    | Bar

[<RequireQualifiedAccess>]
module Foo7072 =
    let foo: Foo7072 = Foo7072.Foo Foo7071.foo

    let tryGetFoo (foo: Foo7072) : Foo7071 option =
        match foo with
        | Foo7072.Foo foo -> Some foo
        | Foo7072.Bar -> None
