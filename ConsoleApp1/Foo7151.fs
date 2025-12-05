namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7151 =
    | Foo of Foo7150
    | Bar

[<RequireQualifiedAccess>]
module Foo7151 =
    let foo: Foo7151 = Foo7151.Foo Foo7150.foo

    let tryGetFoo (foo: Foo7151) : Foo7150 option =
        match foo with
        | Foo7151.Foo foo -> Some foo
        | Foo7151.Bar -> None
