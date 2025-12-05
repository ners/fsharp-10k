namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7075 =
    | Foo of Foo7074
    | Bar

[<RequireQualifiedAccess>]
module Foo7075 =
    let foo: Foo7075 = Foo7075.Foo Foo7074.foo

    let tryGetFoo (foo: Foo7075) : Foo7074 option =
        match foo with
        | Foo7075.Foo foo -> Some foo
        | Foo7075.Bar -> None
