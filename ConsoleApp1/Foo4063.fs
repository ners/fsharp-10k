namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4063 =
    | Foo of Foo4062
    | Bar

[<RequireQualifiedAccess>]
module Foo4063 =
    let foo: Foo4063 = Foo4063.Foo Foo4062.foo

    let tryGetFoo (foo: Foo4063) : Foo4062 option =
        match foo with
        | Foo4063.Foo foo -> Some foo
        | Foo4063.Bar -> None
