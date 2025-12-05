namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7200 =
    | Foo of Foo7199
    | Bar

[<RequireQualifiedAccess>]
module Foo7200 =
    let foo: Foo7200 = Foo7200.Foo Foo7199.foo

    let tryGetFoo (foo: Foo7200) : Foo7199 option =
        match foo with
        | Foo7200.Foo foo -> Some foo
        | Foo7200.Bar -> None
