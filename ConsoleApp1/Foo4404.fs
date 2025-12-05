namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4404 =
    | Foo of Foo4403
    | Bar

[<RequireQualifiedAccess>]
module Foo4404 =
    let foo: Foo4404 = Foo4404.Foo Foo4403.foo

    let tryGetFoo (foo: Foo4404) : Foo4403 option =
        match foo with
        | Foo4404.Foo foo -> Some foo
        | Foo4404.Bar -> None
