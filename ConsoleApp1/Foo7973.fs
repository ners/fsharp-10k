namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7973 =
    | Foo of Foo7972
    | Bar

[<RequireQualifiedAccess>]
module Foo7973 =
    let foo: Foo7973 = Foo7973.Foo Foo7972.foo

    let tryGetFoo (foo: Foo7973) : Foo7972 option =
        match foo with
        | Foo7973.Foo foo -> Some foo
        | Foo7973.Bar -> None
