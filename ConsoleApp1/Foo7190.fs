namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7190 =
    | Foo of Foo7189
    | Bar

[<RequireQualifiedAccess>]
module Foo7190 =
    let foo: Foo7190 = Foo7190.Foo Foo7189.foo

    let tryGetFoo (foo: Foo7190) : Foo7189 option =
        match foo with
        | Foo7190.Foo foo -> Some foo
        | Foo7190.Bar -> None
