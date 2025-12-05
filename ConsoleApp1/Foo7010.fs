namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7010 =
    | Foo of Foo7009
    | Bar

[<RequireQualifiedAccess>]
module Foo7010 =
    let foo: Foo7010 = Foo7010.Foo Foo7009.foo

    let tryGetFoo (foo: Foo7010) : Foo7009 option =
        match foo with
        | Foo7010.Foo foo -> Some foo
        | Foo7010.Bar -> None
