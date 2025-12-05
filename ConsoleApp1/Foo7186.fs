namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7186 =
    | Foo of Foo7185
    | Bar

[<RequireQualifiedAccess>]
module Foo7186 =
    let foo: Foo7186 = Foo7186.Foo Foo7185.foo

    let tryGetFoo (foo: Foo7186) : Foo7185 option =
        match foo with
        | Foo7186.Foo foo -> Some foo
        | Foo7186.Bar -> None
