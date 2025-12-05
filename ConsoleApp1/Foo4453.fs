namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4453 =
    | Foo of Foo4452
    | Bar

[<RequireQualifiedAccess>]
module Foo4453 =
    let foo: Foo4453 = Foo4453.Foo Foo4452.foo

    let tryGetFoo (foo: Foo4453) : Foo4452 option =
        match foo with
        | Foo4453.Foo foo -> Some foo
        | Foo4453.Bar -> None
