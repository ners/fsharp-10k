namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7925 =
    | Foo of Foo7924
    | Bar

[<RequireQualifiedAccess>]
module Foo7925 =
    let foo: Foo7925 = Foo7925.Foo Foo7924.foo

    let tryGetFoo (foo: Foo7925) : Foo7924 option =
        match foo with
        | Foo7925.Foo foo -> Some foo
        | Foo7925.Bar -> None
