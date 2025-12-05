namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4152 =
    | Foo of Foo4151
    | Bar

[<RequireQualifiedAccess>]
module Foo4152 =
    let foo: Foo4152 = Foo4152.Foo Foo4151.foo

    let tryGetFoo (foo: Foo4152) : Foo4151 option =
        match foo with
        | Foo4152.Foo foo -> Some foo
        | Foo4152.Bar -> None
