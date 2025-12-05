namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7978 =
    | Foo of Foo7977
    | Bar

[<RequireQualifiedAccess>]
module Foo7978 =
    let foo: Foo7978 = Foo7978.Foo Foo7977.foo

    let tryGetFoo (foo: Foo7978) : Foo7977 option =
        match foo with
        | Foo7978.Foo foo -> Some foo
        | Foo7978.Bar -> None
