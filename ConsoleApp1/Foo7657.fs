namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7657 =
    | Foo of Foo7656
    | Bar

[<RequireQualifiedAccess>]
module Foo7657 =
    let foo: Foo7657 = Foo7657.Foo Foo7656.foo

    let tryGetFoo (foo: Foo7657) : Foo7656 option =
        match foo with
        | Foo7657.Foo foo -> Some foo
        | Foo7657.Bar -> None
