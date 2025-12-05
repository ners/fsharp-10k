namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7862 =
    | Foo of Foo7861
    | Bar

[<RequireQualifiedAccess>]
module Foo7862 =
    let foo: Foo7862 = Foo7862.Foo Foo7861.foo

    let tryGetFoo (foo: Foo7862) : Foo7861 option =
        match foo with
        | Foo7862.Foo foo -> Some foo
        | Foo7862.Bar -> None
