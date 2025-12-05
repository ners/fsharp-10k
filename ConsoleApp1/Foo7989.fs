namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7989 =
    | Foo of Foo7988
    | Bar

[<RequireQualifiedAccess>]
module Foo7989 =
    let foo: Foo7989 = Foo7989.Foo Foo7988.foo

    let tryGetFoo (foo: Foo7989) : Foo7988 option =
        match foo with
        | Foo7989.Foo foo -> Some foo
        | Foo7989.Bar -> None
