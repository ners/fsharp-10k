namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7514 =
    | Foo of Foo7513
    | Bar

[<RequireQualifiedAccess>]
module Foo7514 =
    let foo: Foo7514 = Foo7514.Foo Foo7513.foo

    let tryGetFoo (foo: Foo7514) : Foo7513 option =
        match foo with
        | Foo7514.Foo foo -> Some foo
        | Foo7514.Bar -> None
