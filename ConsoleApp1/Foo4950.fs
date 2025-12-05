namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4950 =
    | Foo of Foo4949
    | Bar

[<RequireQualifiedAccess>]
module Foo4950 =
    let foo: Foo4950 = Foo4950.Foo Foo4949.foo

    let tryGetFoo (foo: Foo4950) : Foo4949 option =
        match foo with
        | Foo4950.Foo foo -> Some foo
        | Foo4950.Bar -> None
