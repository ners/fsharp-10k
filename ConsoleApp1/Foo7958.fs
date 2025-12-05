namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7958 =
    | Foo of Foo7957
    | Bar

[<RequireQualifiedAccess>]
module Foo7958 =
    let foo: Foo7958 = Foo7958.Foo Foo7957.foo

    let tryGetFoo (foo: Foo7958) : Foo7957 option =
        match foo with
        | Foo7958.Foo foo -> Some foo
        | Foo7958.Bar -> None
