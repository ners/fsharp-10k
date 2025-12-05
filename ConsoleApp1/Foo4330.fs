namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4330 =
    | Foo of Foo4329
    | Bar

[<RequireQualifiedAccess>]
module Foo4330 =
    let foo: Foo4330 = Foo4330.Foo Foo4329.foo

    let tryGetFoo (foo: Foo4330) : Foo4329 option =
        match foo with
        | Foo4330.Foo foo -> Some foo
        | Foo4330.Bar -> None
