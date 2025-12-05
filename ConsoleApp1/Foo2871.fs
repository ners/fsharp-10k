namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2871 =
    | Foo of Foo2870
    | Bar

[<RequireQualifiedAccess>]
module Foo2871 =
    let foo: Foo2871 = Foo2871.Foo Foo2870.foo

    let tryGetFoo (foo: Foo2871) : Foo2870 option =
        match foo with
        | Foo2871.Foo foo -> Some foo
        | Foo2871.Bar -> None
