namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7934 =
    | Foo of Foo7933
    | Bar

[<RequireQualifiedAccess>]
module Foo7934 =
    let foo: Foo7934 = Foo7934.Foo Foo7933.foo

    let tryGetFoo (foo: Foo7934) : Foo7933 option =
        match foo with
        | Foo7934.Foo foo -> Some foo
        | Foo7934.Bar -> None
