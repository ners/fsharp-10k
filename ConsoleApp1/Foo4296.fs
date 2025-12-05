namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4296 =
    | Foo of Foo4295
    | Bar

[<RequireQualifiedAccess>]
module Foo4296 =
    let foo: Foo4296 = Foo4296.Foo Foo4295.foo

    let tryGetFoo (foo: Foo4296) : Foo4295 option =
        match foo with
        | Foo4296.Foo foo -> Some foo
        | Foo4296.Bar -> None
