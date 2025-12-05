namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7951 =
    | Foo of Foo7950
    | Bar

[<RequireQualifiedAccess>]
module Foo7951 =
    let foo: Foo7951 = Foo7951.Foo Foo7950.foo

    let tryGetFoo (foo: Foo7951) : Foo7950 option =
        match foo with
        | Foo7951.Foo foo -> Some foo
        | Foo7951.Bar -> None
