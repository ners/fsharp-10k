namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4036 =
    | Foo of Foo4035
    | Bar

[<RequireQualifiedAccess>]
module Foo4036 =
    let foo: Foo4036 = Foo4036.Foo Foo4035.foo

    let tryGetFoo (foo: Foo4036) : Foo4035 option =
        match foo with
        | Foo4036.Foo foo -> Some foo
        | Foo4036.Bar -> None
