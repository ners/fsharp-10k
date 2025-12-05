namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4482 =
    | Foo of Foo4481
    | Bar

[<RequireQualifiedAccess>]
module Foo4482 =
    let foo: Foo4482 = Foo4482.Foo Foo4481.foo

    let tryGetFoo (foo: Foo4482) : Foo4481 option =
        match foo with
        | Foo4482.Foo foo -> Some foo
        | Foo4482.Bar -> None
