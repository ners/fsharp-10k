namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7976 =
    | Foo of Foo7975
    | Bar

[<RequireQualifiedAccess>]
module Foo7976 =
    let foo: Foo7976 = Foo7976.Foo Foo7975.foo

    let tryGetFoo (foo: Foo7976) : Foo7975 option =
        match foo with
        | Foo7976.Foo foo -> Some foo
        | Foo7976.Bar -> None
