namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4680 =
    | Foo of Foo4679
    | Bar

[<RequireQualifiedAccess>]
module Foo4680 =
    let foo: Foo4680 = Foo4680.Foo Foo4679.foo

    let tryGetFoo (foo: Foo4680) : Foo4679 option =
        match foo with
        | Foo4680.Foo foo -> Some foo
        | Foo4680.Bar -> None
