namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4086 =
    | Foo of Foo4085
    | Bar

[<RequireQualifiedAccess>]
module Foo4086 =
    let foo: Foo4086 = Foo4086.Foo Foo4085.foo

    let tryGetFoo (foo: Foo4086) : Foo4085 option =
        match foo with
        | Foo4086.Foo foo -> Some foo
        | Foo4086.Bar -> None
