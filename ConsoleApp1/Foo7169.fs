namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7169 =
    | Foo of Foo7168
    | Bar

[<RequireQualifiedAccess>]
module Foo7169 =
    let foo: Foo7169 = Foo7169.Foo Foo7168.foo

    let tryGetFoo (foo: Foo7169) : Foo7168 option =
        match foo with
        | Foo7169.Foo foo -> Some foo
        | Foo7169.Bar -> None
