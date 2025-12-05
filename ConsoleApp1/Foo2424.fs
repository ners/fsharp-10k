namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2424 =
    | Foo of Foo2423
    | Bar

[<RequireQualifiedAccess>]
module Foo2424 =
    let foo: Foo2424 = Foo2424.Foo Foo2423.foo

    let tryGetFoo (foo: Foo2424) : Foo2423 option =
        match foo with
        | Foo2424.Foo foo -> Some foo
        | Foo2424.Bar -> None
