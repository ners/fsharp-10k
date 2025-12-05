namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4311 =
    | Foo of Foo4310
    | Bar

[<RequireQualifiedAccess>]
module Foo4311 =
    let foo: Foo4311 = Foo4311.Foo Foo4310.foo

    let tryGetFoo (foo: Foo4311) : Foo4310 option =
        match foo with
        | Foo4311.Foo foo -> Some foo
        | Foo4311.Bar -> None
