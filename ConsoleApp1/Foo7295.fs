namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7295 =
    | Foo of Foo7294
    | Bar

[<RequireQualifiedAccess>]
module Foo7295 =
    let foo: Foo7295 = Foo7295.Foo Foo7294.foo

    let tryGetFoo (foo: Foo7295) : Foo7294 option =
        match foo with
        | Foo7295.Foo foo -> Some foo
        | Foo7295.Bar -> None
