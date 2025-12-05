namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3894 =
    | Foo of Foo3893
    | Bar

[<RequireQualifiedAccess>]
module Foo3894 =
    let foo: Foo3894 = Foo3894.Foo Foo3893.foo

    let tryGetFoo (foo: Foo3894) : Foo3893 option =
        match foo with
        | Foo3894.Foo foo -> Some foo
        | Foo3894.Bar -> None
