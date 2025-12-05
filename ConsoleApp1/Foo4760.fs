namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4760 =
    | Foo of Foo4759
    | Bar

[<RequireQualifiedAccess>]
module Foo4760 =
    let foo: Foo4760 = Foo4760.Foo Foo4759.foo

    let tryGetFoo (foo: Foo4760) : Foo4759 option =
        match foo with
        | Foo4760.Foo foo -> Some foo
        | Foo4760.Bar -> None
