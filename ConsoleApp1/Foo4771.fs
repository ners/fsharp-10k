namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4771 =
    | Foo of Foo4770
    | Bar

[<RequireQualifiedAccess>]
module Foo4771 =
    let foo: Foo4771 = Foo4771.Foo Foo4770.foo

    let tryGetFoo (foo: Foo4771) : Foo4770 option =
        match foo with
        | Foo4771.Foo foo -> Some foo
        | Foo4771.Bar -> None
