namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4452 =
    | Foo of Foo4451
    | Bar

[<RequireQualifiedAccess>]
module Foo4452 =
    let foo: Foo4452 = Foo4452.Foo Foo4451.foo

    let tryGetFoo (foo: Foo4452) : Foo4451 option =
        match foo with
        | Foo4452.Foo foo -> Some foo
        | Foo4452.Bar -> None
