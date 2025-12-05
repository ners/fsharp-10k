namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4919 =
    | Foo of Foo4918
    | Bar

[<RequireQualifiedAccess>]
module Foo4919 =
    let foo: Foo4919 = Foo4919.Foo Foo4918.foo

    let tryGetFoo (foo: Foo4919) : Foo4918 option =
        match foo with
        | Foo4919.Foo foo -> Some foo
        | Foo4919.Bar -> None
