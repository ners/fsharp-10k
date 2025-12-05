namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7043 =
    | Foo of Foo7042
    | Bar

[<RequireQualifiedAccess>]
module Foo7043 =
    let foo: Foo7043 = Foo7043.Foo Foo7042.foo

    let tryGetFoo (foo: Foo7043) : Foo7042 option =
        match foo with
        | Foo7043.Foo foo -> Some foo
        | Foo7043.Bar -> None
