namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4469 =
    | Foo of Foo4468
    | Bar

[<RequireQualifiedAccess>]
module Foo4469 =
    let foo: Foo4469 = Foo4469.Foo Foo4468.foo

    let tryGetFoo (foo: Foo4469) : Foo4468 option =
        match foo with
        | Foo4469.Foo foo -> Some foo
        | Foo4469.Bar -> None
