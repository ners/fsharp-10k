namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7981 =
    | Foo of Foo7980
    | Bar

[<RequireQualifiedAccess>]
module Foo7981 =
    let foo: Foo7981 = Foo7981.Foo Foo7980.foo

    let tryGetFoo (foo: Foo7981) : Foo7980 option =
        match foo with
        | Foo7981.Foo foo -> Some foo
        | Foo7981.Bar -> None
