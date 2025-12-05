namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7039 =
    | Foo of Foo7038
    | Bar

[<RequireQualifiedAccess>]
module Foo7039 =
    let foo: Foo7039 = Foo7039.Foo Foo7038.foo

    let tryGetFoo (foo: Foo7039) : Foo7038 option =
        match foo with
        | Foo7039.Foo foo -> Some foo
        | Foo7039.Bar -> None
