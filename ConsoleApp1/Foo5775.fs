namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5775 =
    | Foo of Foo5774
    | Bar

[<RequireQualifiedAccess>]
module Foo5775 =
    let foo: Foo5775 = Foo5775.Foo Foo5774.foo

    let tryGetFoo (foo: Foo5775) : Foo5774 option =
        match foo with
        | Foo5775.Foo foo -> Some foo
        | Foo5775.Bar -> None
