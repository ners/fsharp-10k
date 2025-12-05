namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7805 =
    | Foo of Foo7804
    | Bar

[<RequireQualifiedAccess>]
module Foo7805 =
    let foo: Foo7805 = Foo7805.Foo Foo7804.foo

    let tryGetFoo (foo: Foo7805) : Foo7804 option =
        match foo with
        | Foo7805.Foo foo -> Some foo
        | Foo7805.Bar -> None
