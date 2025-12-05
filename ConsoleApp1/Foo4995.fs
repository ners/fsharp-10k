namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4995 =
    | Foo of Foo4994
    | Bar

[<RequireQualifiedAccess>]
module Foo4995 =
    let foo: Foo4995 = Foo4995.Foo Foo4994.foo

    let tryGetFoo (foo: Foo4995) : Foo4994 option =
        match foo with
        | Foo4995.Foo foo -> Some foo
        | Foo4995.Bar -> None
