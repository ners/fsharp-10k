namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7806 =
    | Foo of Foo7805
    | Bar

[<RequireQualifiedAccess>]
module Foo7806 =
    let foo: Foo7806 = Foo7806.Foo Foo7805.foo

    let tryGetFoo (foo: Foo7806) : Foo7805 option =
        match foo with
        | Foo7806.Foo foo -> Some foo
        | Foo7806.Bar -> None
