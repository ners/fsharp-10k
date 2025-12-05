namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4979 =
    | Foo of Foo4978
    | Bar

[<RequireQualifiedAccess>]
module Foo4979 =
    let foo: Foo4979 = Foo4979.Foo Foo4978.foo

    let tryGetFoo (foo: Foo4979) : Foo4978 option =
        match foo with
        | Foo4979.Foo foo -> Some foo
        | Foo4979.Bar -> None
