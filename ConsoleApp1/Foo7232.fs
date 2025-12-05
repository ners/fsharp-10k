namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7232 =
    | Foo of Foo7231
    | Bar

[<RequireQualifiedAccess>]
module Foo7232 =
    let foo: Foo7232 = Foo7232.Foo Foo7231.foo

    let tryGetFoo (foo: Foo7232) : Foo7231 option =
        match foo with
        | Foo7232.Foo foo -> Some foo
        | Foo7232.Bar -> None
