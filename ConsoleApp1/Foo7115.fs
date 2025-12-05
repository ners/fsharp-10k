namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7115 =
    | Foo of Foo7114
    | Bar

[<RequireQualifiedAccess>]
module Foo7115 =
    let foo: Foo7115 = Foo7115.Foo Foo7114.foo

    let tryGetFoo (foo: Foo7115) : Foo7114 option =
        match foo with
        | Foo7115.Foo foo -> Some foo
        | Foo7115.Bar -> None
