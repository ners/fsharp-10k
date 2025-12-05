namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4632 =
    | Foo of Foo4631
    | Bar

[<RequireQualifiedAccess>]
module Foo4632 =
    let foo: Foo4632 = Foo4632.Foo Foo4631.foo

    let tryGetFoo (foo: Foo4632) : Foo4631 option =
        match foo with
        | Foo4632.Foo foo -> Some foo
        | Foo4632.Bar -> None
