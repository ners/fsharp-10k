namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4496 =
    | Foo of Foo4495
    | Bar

[<RequireQualifiedAccess>]
module Foo4496 =
    let foo: Foo4496 = Foo4496.Foo Foo4495.foo

    let tryGetFoo (foo: Foo4496) : Foo4495 option =
        match foo with
        | Foo4496.Foo foo -> Some foo
        | Foo4496.Bar -> None
