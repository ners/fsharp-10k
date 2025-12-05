namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7068 =
    | Foo of Foo7067
    | Bar

[<RequireQualifiedAccess>]
module Foo7068 =
    let foo: Foo7068 = Foo7068.Foo Foo7067.foo

    let tryGetFoo (foo: Foo7068) : Foo7067 option =
        match foo with
        | Foo7068.Foo foo -> Some foo
        | Foo7068.Bar -> None
