namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7947 =
    | Foo of Foo7946
    | Bar

[<RequireQualifiedAccess>]
module Foo7947 =
    let foo: Foo7947 = Foo7947.Foo Foo7946.foo

    let tryGetFoo (foo: Foo7947) : Foo7946 option =
        match foo with
        | Foo7947.Foo foo -> Some foo
        | Foo7947.Bar -> None
