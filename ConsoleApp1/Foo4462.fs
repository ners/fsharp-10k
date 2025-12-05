namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4462 =
    | Foo of Foo4461
    | Bar

[<RequireQualifiedAccess>]
module Foo4462 =
    let foo: Foo4462 = Foo4462.Foo Foo4461.foo

    let tryGetFoo (foo: Foo4462) : Foo4461 option =
        match foo with
        | Foo4462.Foo foo -> Some foo
        | Foo4462.Bar -> None
