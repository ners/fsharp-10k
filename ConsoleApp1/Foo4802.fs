namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4802 =
    | Foo of Foo4801
    | Bar

[<RequireQualifiedAccess>]
module Foo4802 =
    let foo: Foo4802 = Foo4802.Foo Foo4801.foo

    let tryGetFoo (foo: Foo4802) : Foo4801 option =
        match foo with
        | Foo4802.Foo foo -> Some foo
        | Foo4802.Bar -> None
