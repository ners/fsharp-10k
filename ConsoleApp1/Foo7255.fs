namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7255 =
    | Foo of Foo7254
    | Bar

[<RequireQualifiedAccess>]
module Foo7255 =
    let foo: Foo7255 = Foo7255.Foo Foo7254.foo

    let tryGetFoo (foo: Foo7255) : Foo7254 option =
        match foo with
        | Foo7255.Foo foo -> Some foo
        | Foo7255.Bar -> None
