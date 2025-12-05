namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5480 =
    | Foo of Foo5479
    | Bar

[<RequireQualifiedAccess>]
module Foo5480 =
    let foo: Foo5480 = Foo5480.Foo Foo5479.foo

    let tryGetFoo (foo: Foo5480) : Foo5479 option =
        match foo with
        | Foo5480.Foo foo -> Some foo
        | Foo5480.Bar -> None
