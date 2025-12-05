namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4544 =
    | Foo of Foo4543
    | Bar

[<RequireQualifiedAccess>]
module Foo4544 =
    let foo: Foo4544 = Foo4544.Foo Foo4543.foo

    let tryGetFoo (foo: Foo4544) : Foo4543 option =
        match foo with
        | Foo4544.Foo foo -> Some foo
        | Foo4544.Bar -> None
