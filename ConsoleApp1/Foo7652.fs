namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7652 =
    | Foo of Foo7651
    | Bar

[<RequireQualifiedAccess>]
module Foo7652 =
    let foo: Foo7652 = Foo7652.Foo Foo7651.foo

    let tryGetFoo (foo: Foo7652) : Foo7651 option =
        match foo with
        | Foo7652.Foo foo -> Some foo
        | Foo7652.Bar -> None
