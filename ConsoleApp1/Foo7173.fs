namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7173 =
    | Foo of Foo7172
    | Bar

[<RequireQualifiedAccess>]
module Foo7173 =
    let foo: Foo7173 = Foo7173.Foo Foo7172.foo

    let tryGetFoo (foo: Foo7173) : Foo7172 option =
        match foo with
        | Foo7173.Foo foo -> Some foo
        | Foo7173.Bar -> None
