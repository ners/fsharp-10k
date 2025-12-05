namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7926 =
    | Foo of Foo7925
    | Bar

[<RequireQualifiedAccess>]
module Foo7926 =
    let foo: Foo7926 = Foo7926.Foo Foo7925.foo

    let tryGetFoo (foo: Foo7926) : Foo7925 option =
        match foo with
        | Foo7926.Foo foo -> Some foo
        | Foo7926.Bar -> None
