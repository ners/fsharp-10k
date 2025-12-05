namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7975 =
    | Foo of Foo7974
    | Bar

[<RequireQualifiedAccess>]
module Foo7975 =
    let foo: Foo7975 = Foo7975.Foo Foo7974.foo

    let tryGetFoo (foo: Foo7975) : Foo7974 option =
        match foo with
        | Foo7975.Foo foo -> Some foo
        | Foo7975.Bar -> None
