namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3482 =
    | Foo of Foo3481
    | Bar

[<RequireQualifiedAccess>]
module Foo3482 =
    let foo: Foo3482 = Foo3482.Foo Foo3481.foo

    let tryGetFoo (foo: Foo3482) : Foo3481 option =
        match foo with
        | Foo3482.Foo foo -> Some foo
        | Foo3482.Bar -> None
