namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4502 =
    | Foo of Foo4501
    | Bar

[<RequireQualifiedAccess>]
module Foo4502 =
    let foo: Foo4502 = Foo4502.Foo Foo4501.foo

    let tryGetFoo (foo: Foo4502) : Foo4501 option =
        match foo with
        | Foo4502.Foo foo -> Some foo
        | Foo4502.Bar -> None
