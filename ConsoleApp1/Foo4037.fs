namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4037 =
    | Foo of Foo4036
    | Bar

[<RequireQualifiedAccess>]
module Foo4037 =
    let foo: Foo4037 = Foo4037.Foo Foo4036.foo

    let tryGetFoo (foo: Foo4037) : Foo4036 option =
        match foo with
        | Foo4037.Foo foo -> Some foo
        | Foo4037.Bar -> None
