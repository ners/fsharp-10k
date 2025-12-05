namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7114 =
    | Foo of Foo7113
    | Bar

[<RequireQualifiedAccess>]
module Foo7114 =
    let foo: Foo7114 = Foo7114.Foo Foo7113.foo

    let tryGetFoo (foo: Foo7114) : Foo7113 option =
        match foo with
        | Foo7114.Foo foo -> Some foo
        | Foo7114.Bar -> None
