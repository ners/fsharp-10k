namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4806 =
    | Foo of Foo4805
    | Bar

[<RequireQualifiedAccess>]
module Foo4806 =
    let foo: Foo4806 = Foo4806.Foo Foo4805.foo

    let tryGetFoo (foo: Foo4806) : Foo4805 option =
        match foo with
        | Foo4806.Foo foo -> Some foo
        | Foo4806.Bar -> None
