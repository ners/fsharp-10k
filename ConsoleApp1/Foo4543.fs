namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4543 =
    | Foo of Foo4542
    | Bar

[<RequireQualifiedAccess>]
module Foo4543 =
    let foo: Foo4543 = Foo4543.Foo Foo4542.foo

    let tryGetFoo (foo: Foo4543) : Foo4542 option =
        match foo with
        | Foo4543.Foo foo -> Some foo
        | Foo4543.Bar -> None
