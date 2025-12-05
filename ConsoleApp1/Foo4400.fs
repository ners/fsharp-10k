namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4400 =
    | Foo of Foo4399
    | Bar

[<RequireQualifiedAccess>]
module Foo4400 =
    let foo: Foo4400 = Foo4400.Foo Foo4399.foo

    let tryGetFoo (foo: Foo4400) : Foo4399 option =
        match foo with
        | Foo4400.Foo foo -> Some foo
        | Foo4400.Bar -> None
