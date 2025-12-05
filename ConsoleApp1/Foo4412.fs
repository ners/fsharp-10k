namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4412 =
    | Foo of Foo4411
    | Bar

[<RequireQualifiedAccess>]
module Foo4412 =
    let foo: Foo4412 = Foo4412.Foo Foo4411.foo

    let tryGetFoo (foo: Foo4412) : Foo4411 option =
        match foo with
        | Foo4412.Foo foo -> Some foo
        | Foo4412.Bar -> None
