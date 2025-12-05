namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4085 =
    | Foo of Foo4084
    | Bar

[<RequireQualifiedAccess>]
module Foo4085 =
    let foo: Foo4085 = Foo4085.Foo Foo4084.foo

    let tryGetFoo (foo: Foo4085) : Foo4084 option =
        match foo with
        | Foo4085.Foo foo -> Some foo
        | Foo4085.Bar -> None
