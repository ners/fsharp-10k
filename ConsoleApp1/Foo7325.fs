namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7325 =
    | Foo of Foo7324
    | Bar

[<RequireQualifiedAccess>]
module Foo7325 =
    let foo: Foo7325 = Foo7325.Foo Foo7324.foo

    let tryGetFoo (foo: Foo7325) : Foo7324 option =
        match foo with
        | Foo7325.Foo foo -> Some foo
        | Foo7325.Bar -> None
