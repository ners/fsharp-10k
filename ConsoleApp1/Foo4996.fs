namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4996 =
    | Foo of Foo4995
    | Bar

[<RequireQualifiedAccess>]
module Foo4996 =
    let foo: Foo4996 = Foo4996.Foo Foo4995.foo

    let tryGetFoo (foo: Foo4996) : Foo4995 option =
        match foo with
        | Foo4996.Foo foo -> Some foo
        | Foo4996.Bar -> None
