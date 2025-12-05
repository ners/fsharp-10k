namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo79 =
    | Foo of Foo78
    | Bar

[<RequireQualifiedAccess>]
module Foo79 =
    let foo: Foo79 = Foo79.Foo Foo78.foo

    let tryGetFoo (foo: Foo79) : Foo78 option =
        match foo with
        | Foo79.Foo foo -> Some foo
        | Foo79.Bar -> None
