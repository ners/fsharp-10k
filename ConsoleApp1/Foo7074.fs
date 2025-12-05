namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7074 =
    | Foo of Foo7073
    | Bar

[<RequireQualifiedAccess>]
module Foo7074 =
    let foo: Foo7074 = Foo7074.Foo Foo7073.foo

    let tryGetFoo (foo: Foo7074) : Foo7073 option =
        match foo with
        | Foo7074.Foo foo -> Some foo
        | Foo7074.Bar -> None
