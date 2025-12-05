namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4458 =
    | Foo of Foo4457
    | Bar

[<RequireQualifiedAccess>]
module Foo4458 =
    let foo: Foo4458 = Foo4458.Foo Foo4457.foo

    let tryGetFoo (foo: Foo4458) : Foo4457 option =
        match foo with
        | Foo4458.Foo foo -> Some foo
        | Foo4458.Bar -> None
