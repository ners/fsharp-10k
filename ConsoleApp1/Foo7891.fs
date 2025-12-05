namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7891 =
    | Foo of Foo7890
    | Bar

[<RequireQualifiedAccess>]
module Foo7891 =
    let foo: Foo7891 = Foo7891.Foo Foo7890.foo

    let tryGetFoo (foo: Foo7891) : Foo7890 option =
        match foo with
        | Foo7891.Foo foo -> Some foo
        | Foo7891.Bar -> None
