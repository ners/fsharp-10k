namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7990 =
    | Foo of Foo7989
    | Bar

[<RequireQualifiedAccess>]
module Foo7990 =
    let foo: Foo7990 = Foo7990.Foo Foo7989.foo

    let tryGetFoo (foo: Foo7990) : Foo7989 option =
        match foo with
        | Foo7990.Foo foo -> Some foo
        | Foo7990.Bar -> None
