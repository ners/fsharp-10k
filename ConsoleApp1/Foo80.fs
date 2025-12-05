namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo80 =
    | Foo of Foo79
    | Bar

[<RequireQualifiedAccess>]
module Foo80 =
    let foo: Foo80 = Foo80.Foo Foo79.foo

    let tryGetFoo (foo: Foo80) : Foo79 option =
        match foo with
        | Foo80.Foo foo -> Some foo
        | Foo80.Bar -> None
