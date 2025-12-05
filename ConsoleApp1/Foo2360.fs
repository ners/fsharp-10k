namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2360 =
    | Foo of Foo2359
    | Bar

[<RequireQualifiedAccess>]
module Foo2360 =
    let foo: Foo2360 = Foo2360.Foo Foo2359.foo

    let tryGetFoo (foo: Foo2360) : Foo2359 option =
        match foo with
        | Foo2360.Foo foo -> Some foo
        | Foo2360.Bar -> None
