namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4748 =
    | Foo of Foo4747
    | Bar

[<RequireQualifiedAccess>]
module Foo4748 =
    let foo: Foo4748 = Foo4748.Foo Foo4747.foo

    let tryGetFoo (foo: Foo4748) : Foo4747 option =
        match foo with
        | Foo4748.Foo foo -> Some foo
        | Foo4748.Bar -> None
