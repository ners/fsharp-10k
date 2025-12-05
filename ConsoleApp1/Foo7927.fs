namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7927 =
    | Foo of Foo7926
    | Bar

[<RequireQualifiedAccess>]
module Foo7927 =
    let foo: Foo7927 = Foo7927.Foo Foo7926.foo

    let tryGetFoo (foo: Foo7927) : Foo7926 option =
        match foo with
        | Foo7927.Foo foo -> Some foo
        | Foo7927.Bar -> None
