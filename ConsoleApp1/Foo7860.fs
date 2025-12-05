namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7860 =
    | Foo of Foo7859
    | Bar

[<RequireQualifiedAccess>]
module Foo7860 =
    let foo: Foo7860 = Foo7860.Foo Foo7859.foo

    let tryGetFoo (foo: Foo7860) : Foo7859 option =
        match foo with
        | Foo7860.Foo foo -> Some foo
        | Foo7860.Bar -> None
