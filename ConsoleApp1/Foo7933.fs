namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7933 =
    | Foo of Foo7932
    | Bar

[<RequireQualifiedAccess>]
module Foo7933 =
    let foo: Foo7933 = Foo7933.Foo Foo7932.foo

    let tryGetFoo (foo: Foo7933) : Foo7932 option =
        match foo with
        | Foo7933.Foo foo -> Some foo
        | Foo7933.Bar -> None
