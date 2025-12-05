namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4855 =
    | Foo of Foo4854
    | Bar

[<RequireQualifiedAccess>]
module Foo4855 =
    let foo: Foo4855 = Foo4855.Foo Foo4854.foo

    let tryGetFoo (foo: Foo4855) : Foo4854 option =
        match foo with
        | Foo4855.Foo foo -> Some foo
        | Foo4855.Bar -> None
