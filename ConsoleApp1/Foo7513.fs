namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7513 =
    | Foo of Foo7512
    | Bar

[<RequireQualifiedAccess>]
module Foo7513 =
    let foo: Foo7513 = Foo7513.Foo Foo7512.foo

    let tryGetFoo (foo: Foo7513) : Foo7512 option =
        match foo with
        | Foo7513.Foo foo -> Some foo
        | Foo7513.Bar -> None
