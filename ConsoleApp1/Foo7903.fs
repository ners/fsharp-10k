namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7903 =
    | Foo of Foo7902
    | Bar

[<RequireQualifiedAccess>]
module Foo7903 =
    let foo: Foo7903 = Foo7903.Foo Foo7902.foo

    let tryGetFoo (foo: Foo7903) : Foo7902 option =
        match foo with
        | Foo7903.Foo foo -> Some foo
        | Foo7903.Bar -> None
