namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7014 =
    | Foo of Foo7013
    | Bar

[<RequireQualifiedAccess>]
module Foo7014 =
    let foo: Foo7014 = Foo7014.Foo Foo7013.foo

    let tryGetFoo (foo: Foo7014) : Foo7013 option =
        match foo with
        | Foo7014.Foo foo -> Some foo
        | Foo7014.Bar -> None
