namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7845 =
    | Foo of Foo7844
    | Bar

[<RequireQualifiedAccess>]
module Foo7845 =
    let foo: Foo7845 = Foo7845.Foo Foo7844.foo

    let tryGetFoo (foo: Foo7845) : Foo7844 option =
        match foo with
        | Foo7845.Foo foo -> Some foo
        | Foo7845.Bar -> None
