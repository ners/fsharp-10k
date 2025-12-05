namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4811 =
    | Foo of Foo4810
    | Bar

[<RequireQualifiedAccess>]
module Foo4811 =
    let foo: Foo4811 = Foo4811.Foo Foo4810.foo

    let tryGetFoo (foo: Foo4811) : Foo4810 option =
        match foo with
        | Foo4811.Foo foo -> Some foo
        | Foo4811.Bar -> None
