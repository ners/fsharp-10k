namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3371 =
    | Foo of Foo3370
    | Bar

[<RequireQualifiedAccess>]
module Foo3371 =
    let foo: Foo3371 = Foo3371.Foo Foo3370.foo

    let tryGetFoo (foo: Foo3371) : Foo3370 option =
        match foo with
        | Foo3371.Foo foo -> Some foo
        | Foo3371.Bar -> None
