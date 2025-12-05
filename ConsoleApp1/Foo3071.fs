namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3071 =
    | Foo of Foo3070
    | Bar

[<RequireQualifiedAccess>]
module Foo3071 =
    let foo: Foo3071 = Foo3071.Foo Foo3070.foo

    let tryGetFoo (foo: Foo3071) : Foo3070 option =
        match foo with
        | Foo3071.Foo foo -> Some foo
        | Foo3071.Bar -> None
