namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4120 =
    | Foo of Foo4119
    | Bar

[<RequireQualifiedAccess>]
module Foo4120 =
    let foo: Foo4120 = Foo4120.Foo Foo4119.foo

    let tryGetFoo (foo: Foo4120) : Foo4119 option =
        match foo with
        | Foo4120.Foo foo -> Some foo
        | Foo4120.Bar -> None
