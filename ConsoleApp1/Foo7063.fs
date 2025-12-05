namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7063 =
    | Foo of Foo7062
    | Bar

[<RequireQualifiedAccess>]
module Foo7063 =
    let foo: Foo7063 = Foo7063.Foo Foo7062.foo

    let tryGetFoo (foo: Foo7063) : Foo7062 option =
        match foo with
        | Foo7063.Foo foo -> Some foo
        | Foo7063.Bar -> None
