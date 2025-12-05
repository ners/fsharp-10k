namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7028 =
    | Foo of Foo7027
    | Bar

[<RequireQualifiedAccess>]
module Foo7028 =
    let foo: Foo7028 = Foo7028.Foo Foo7027.foo

    let tryGetFoo (foo: Foo7028) : Foo7027 option =
        match foo with
        | Foo7028.Foo foo -> Some foo
        | Foo7028.Bar -> None
