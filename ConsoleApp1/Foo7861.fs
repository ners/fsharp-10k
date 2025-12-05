namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7861 =
    | Foo of Foo7860
    | Bar

[<RequireQualifiedAccess>]
module Foo7861 =
    let foo: Foo7861 = Foo7861.Foo Foo7860.foo

    let tryGetFoo (foo: Foo7861) : Foo7860 option =
        match foo with
        | Foo7861.Foo foo -> Some foo
        | Foo7861.Bar -> None
