namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4700 =
    | Foo of Foo4699
    | Bar

[<RequireQualifiedAccess>]
module Foo4700 =
    let foo: Foo4700 = Foo4700.Foo Foo4699.foo

    let tryGetFoo (foo: Foo4700) : Foo4699 option =
        match foo with
        | Foo4700.Foo foo -> Some foo
        | Foo4700.Bar -> None
