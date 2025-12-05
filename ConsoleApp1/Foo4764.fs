namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4764 =
    | Foo of Foo4763
    | Bar

[<RequireQualifiedAccess>]
module Foo4764 =
    let foo: Foo4764 = Foo4764.Foo Foo4763.foo

    let tryGetFoo (foo: Foo4764) : Foo4763 option =
        match foo with
        | Foo4764.Foo foo -> Some foo
        | Foo4764.Bar -> None
