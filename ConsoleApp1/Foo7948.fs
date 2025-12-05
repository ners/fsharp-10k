namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7948 =
    | Foo of Foo7947
    | Bar

[<RequireQualifiedAccess>]
module Foo7948 =
    let foo: Foo7948 = Foo7948.Foo Foo7947.foo

    let tryGetFoo (foo: Foo7948) : Foo7947 option =
        match foo with
        | Foo7948.Foo foo -> Some foo
        | Foo7948.Bar -> None
