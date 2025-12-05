namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7570 =
    | Foo of Foo7569
    | Bar

[<RequireQualifiedAccess>]
module Foo7570 =
    let foo: Foo7570 = Foo7570.Foo Foo7569.foo

    let tryGetFoo (foo: Foo7570) : Foo7569 option =
        match foo with
        | Foo7570.Foo foo -> Some foo
        | Foo7570.Bar -> None
