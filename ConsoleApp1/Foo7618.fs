namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7618 =
    | Foo of Foo7617
    | Bar

[<RequireQualifiedAccess>]
module Foo7618 =
    let foo: Foo7618 = Foo7618.Foo Foo7617.foo

    let tryGetFoo (foo: Foo7618) : Foo7617 option =
        match foo with
        | Foo7618.Foo foo -> Some foo
        | Foo7618.Bar -> None
