namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4768 =
    | Foo of Foo4767
    | Bar

[<RequireQualifiedAccess>]
module Foo4768 =
    let foo: Foo4768 = Foo4768.Foo Foo4767.foo

    let tryGetFoo (foo: Foo4768) : Foo4767 option =
        match foo with
        | Foo4768.Foo foo -> Some foo
        | Foo4768.Bar -> None
