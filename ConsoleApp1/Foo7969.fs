namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7969 =
    | Foo of Foo7968
    | Bar

[<RequireQualifiedAccess>]
module Foo7969 =
    let foo: Foo7969 = Foo7969.Foo Foo7968.foo

    let tryGetFoo (foo: Foo7969) : Foo7968 option =
        match foo with
        | Foo7969.Foo foo -> Some foo
        | Foo7969.Bar -> None
