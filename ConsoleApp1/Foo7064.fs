namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7064 =
    | Foo of Foo7063
    | Bar

[<RequireQualifiedAccess>]
module Foo7064 =
    let foo: Foo7064 = Foo7064.Foo Foo7063.foo

    let tryGetFoo (foo: Foo7064) : Foo7063 option =
        match foo with
        | Foo7064.Foo foo -> Some foo
        | Foo7064.Bar -> None
