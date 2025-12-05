namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4763 =
    | Foo of Foo4762
    | Bar

[<RequireQualifiedAccess>]
module Foo4763 =
    let foo: Foo4763 = Foo4763.Foo Foo4762.foo

    let tryGetFoo (foo: Foo4763) : Foo4762 option =
        match foo with
        | Foo4763.Foo foo -> Some foo
        | Foo4763.Bar -> None
