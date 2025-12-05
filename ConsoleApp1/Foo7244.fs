namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7244 =
    | Foo of Foo7243
    | Bar

[<RequireQualifiedAccess>]
module Foo7244 =
    let foo: Foo7244 = Foo7244.Foo Foo7243.foo

    let tryGetFoo (foo: Foo7244) : Foo7243 option =
        match foo with
        | Foo7244.Foo foo -> Some foo
        | Foo7244.Bar -> None
