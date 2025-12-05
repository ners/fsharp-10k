namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4248 =
    | Foo of Foo4247
    | Bar

[<RequireQualifiedAccess>]
module Foo4248 =
    let foo: Foo4248 = Foo4248.Foo Foo4247.foo

    let tryGetFoo (foo: Foo4248) : Foo4247 option =
        match foo with
        | Foo4248.Foo foo -> Some foo
        | Foo4248.Bar -> None
