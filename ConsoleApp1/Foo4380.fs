namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4380 =
    | Foo of Foo4379
    | Bar

[<RequireQualifiedAccess>]
module Foo4380 =
    let foo: Foo4380 = Foo4380.Foo Foo4379.foo

    let tryGetFoo (foo: Foo4380) : Foo4379 option =
        match foo with
        | Foo4380.Foo foo -> Some foo
        | Foo4380.Bar -> None
