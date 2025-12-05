namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7117 =
    | Foo of Foo7116
    | Bar

[<RequireQualifiedAccess>]
module Foo7117 =
    let foo: Foo7117 = Foo7117.Foo Foo7116.foo

    let tryGetFoo (foo: Foo7117) : Foo7116 option =
        match foo with
        | Foo7117.Foo foo -> Some foo
        | Foo7117.Bar -> None
