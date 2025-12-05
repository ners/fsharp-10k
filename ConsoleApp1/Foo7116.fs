namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7116 =
    | Foo of Foo7115
    | Bar

[<RequireQualifiedAccess>]
module Foo7116 =
    let foo: Foo7116 = Foo7116.Foo Foo7115.foo

    let tryGetFoo (foo: Foo7116) : Foo7115 option =
        match foo with
        | Foo7116.Foo foo -> Some foo
        | Foo7116.Bar -> None
