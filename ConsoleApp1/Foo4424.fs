namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4424 =
    | Foo of Foo4423
    | Bar

[<RequireQualifiedAccess>]
module Foo4424 =
    let foo: Foo4424 = Foo4424.Foo Foo4423.foo

    let tryGetFoo (foo: Foo4424) : Foo4423 option =
        match foo with
        | Foo4424.Foo foo -> Some foo
        | Foo4424.Bar -> None
