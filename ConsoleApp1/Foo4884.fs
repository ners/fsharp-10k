namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4884 =
    | Foo of Foo4883
    | Bar

[<RequireQualifiedAccess>]
module Foo4884 =
    let foo: Foo4884 = Foo4884.Foo Foo4883.foo

    let tryGetFoo (foo: Foo4884) : Foo4883 option =
        match foo with
        | Foo4884.Foo foo -> Some foo
        | Foo4884.Bar -> None
