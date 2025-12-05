namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5734 =
    | Foo of Foo5733
    | Bar

[<RequireQualifiedAccess>]
module Foo5734 =
    let foo: Foo5734 = Foo5734.Foo Foo5733.foo

    let tryGetFoo (foo: Foo5734) : Foo5733 option =
        match foo with
        | Foo5734.Foo foo -> Some foo
        | Foo5734.Bar -> None
