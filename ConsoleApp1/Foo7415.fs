namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7415 =
    | Foo of Foo7414
    | Bar

[<RequireQualifiedAccess>]
module Foo7415 =
    let foo: Foo7415 = Foo7415.Foo Foo7414.foo

    let tryGetFoo (foo: Foo7415) : Foo7414 option =
        match foo with
        | Foo7415.Foo foo -> Some foo
        | Foo7415.Bar -> None
