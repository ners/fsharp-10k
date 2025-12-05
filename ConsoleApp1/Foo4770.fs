namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4770 =
    | Foo of Foo4769
    | Bar

[<RequireQualifiedAccess>]
module Foo4770 =
    let foo: Foo4770 = Foo4770.Foo Foo4769.foo

    let tryGetFoo (foo: Foo4770) : Foo4769 option =
        match foo with
        | Foo4770.Foo foo -> Some foo
        | Foo4770.Bar -> None
