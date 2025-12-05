namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7066 =
    | Foo of Foo7065
    | Bar

[<RequireQualifiedAccess>]
module Foo7066 =
    let foo: Foo7066 = Foo7066.Foo Foo7065.foo

    let tryGetFoo (foo: Foo7066) : Foo7065 option =
        match foo with
        | Foo7066.Foo foo -> Some foo
        | Foo7066.Bar -> None
