namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4759 =
    | Foo of Foo4758
    | Bar

[<RequireQualifiedAccess>]
module Foo4759 =
    let foo: Foo4759 = Foo4759.Foo Foo4758.foo

    let tryGetFoo (foo: Foo4759) : Foo4758 option =
        match foo with
        | Foo4759.Foo foo -> Some foo
        | Foo4759.Bar -> None
