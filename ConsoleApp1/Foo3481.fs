namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3481 =
    | Foo of Foo3480
    | Bar

[<RequireQualifiedAccess>]
module Foo3481 =
    let foo: Foo3481 = Foo3481.Foo Foo3480.foo

    let tryGetFoo (foo: Foo3481) : Foo3480 option =
        match foo with
        | Foo3481.Foo foo -> Some foo
        | Foo3481.Bar -> None
