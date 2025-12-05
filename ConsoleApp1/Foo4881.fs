namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4881 =
    | Foo of Foo4880
    | Bar

[<RequireQualifiedAccess>]
module Foo4881 =
    let foo: Foo4881 = Foo4881.Foo Foo4880.foo

    let tryGetFoo (foo: Foo4881) : Foo4880 option =
        match foo with
        | Foo4881.Foo foo -> Some foo
        | Foo4881.Bar -> None
