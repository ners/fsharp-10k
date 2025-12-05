namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4671 =
    | Foo of Foo4670
    | Bar

[<RequireQualifiedAccess>]
module Foo4671 =
    let foo: Foo4671 = Foo4671.Foo Foo4670.foo

    let tryGetFoo (foo: Foo4671) : Foo4670 option =
        match foo with
        | Foo4671.Foo foo -> Some foo
        | Foo4671.Bar -> None
