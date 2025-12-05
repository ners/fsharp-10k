namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4121 =
    | Foo of Foo4120
    | Bar

[<RequireQualifiedAccess>]
module Foo4121 =
    let foo: Foo4121 = Foo4121.Foo Foo4120.foo

    let tryGetFoo (foo: Foo4121) : Foo4120 option =
        match foo with
        | Foo4121.Foo foo -> Some foo
        | Foo4121.Bar -> None
