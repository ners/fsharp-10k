namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4883 =
    | Foo of Foo4882
    | Bar

[<RequireQualifiedAccess>]
module Foo4883 =
    let foo: Foo4883 = Foo4883.Foo Foo4882.foo

    let tryGetFoo (foo: Foo4883) : Foo4882 option =
        match foo with
        | Foo4883.Foo foo -> Some foo
        | Foo4883.Bar -> None
