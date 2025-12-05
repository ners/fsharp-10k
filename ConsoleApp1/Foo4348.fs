namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4348 =
    | Foo of Foo4347
    | Bar

[<RequireQualifiedAccess>]
module Foo4348 =
    let foo: Foo4348 = Foo4348.Foo Foo4347.foo

    let tryGetFoo (foo: Foo4348) : Foo4347 option =
        match foo with
        | Foo4348.Foo foo -> Some foo
        | Foo4348.Bar -> None
