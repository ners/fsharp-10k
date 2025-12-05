namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4781 =
    | Foo of Foo4780
    | Bar

[<RequireQualifiedAccess>]
module Foo4781 =
    let foo: Foo4781 = Foo4781.Foo Foo4780.foo

    let tryGetFoo (foo: Foo4781) : Foo4780 option =
        match foo with
        | Foo4781.Foo foo -> Some foo
        | Foo4781.Bar -> None
