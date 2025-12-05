namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo373 =
    | Foo of Foo372
    | Bar

[<RequireQualifiedAccess>]
module Foo373 =
    let foo: Foo373 = Foo373.Foo Foo372.foo

    let tryGetFoo (foo: Foo373) : Foo372 option =
        match foo with
        | Foo373.Foo foo -> Some foo
        | Foo373.Bar -> None
