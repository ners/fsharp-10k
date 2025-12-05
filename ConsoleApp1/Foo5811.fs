namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5811 =
    | Foo of Foo5810
    | Bar

[<RequireQualifiedAccess>]
module Foo5811 =
    let foo: Foo5811 = Foo5811.Foo Foo5810.foo

    let tryGetFoo (foo: Foo5811) : Foo5810 option =
        match foo with
        | Foo5811.Foo foo -> Some foo
        | Foo5811.Bar -> None
