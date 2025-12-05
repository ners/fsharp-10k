namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7191 =
    | Foo of Foo7190
    | Bar

[<RequireQualifiedAccess>]
module Foo7191 =
    let foo: Foo7191 = Foo7191.Foo Foo7190.foo

    let tryGetFoo (foo: Foo7191) : Foo7190 option =
        match foo with
        | Foo7191.Foo foo -> Some foo
        | Foo7191.Bar -> None
