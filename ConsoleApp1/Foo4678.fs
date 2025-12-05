namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4678 =
    | Foo of Foo4677
    | Bar

[<RequireQualifiedAccess>]
module Foo4678 =
    let foo: Foo4678 = Foo4678.Foo Foo4677.foo

    let tryGetFoo (foo: Foo4678) : Foo4677 option =
        match foo with
        | Foo4678.Foo foo -> Some foo
        | Foo4678.Bar -> None
