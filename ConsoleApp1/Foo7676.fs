namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7676 =
    | Foo of Foo7675
    | Bar

[<RequireQualifiedAccess>]
module Foo7676 =
    let foo: Foo7676 = Foo7676.Foo Foo7675.foo

    let tryGetFoo (foo: Foo7676) : Foo7675 option =
        match foo with
        | Foo7676.Foo foo -> Some foo
        | Foo7676.Bar -> None
