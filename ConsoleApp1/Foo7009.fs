namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7009 =
    | Foo of Foo7008
    | Bar

[<RequireQualifiedAccess>]
module Foo7009 =
    let foo: Foo7009 = Foo7009.Foo Foo7008.foo

    let tryGetFoo (foo: Foo7009) : Foo7008 option =
        match foo with
        | Foo7009.Foo foo -> Some foo
        | Foo7009.Bar -> None
