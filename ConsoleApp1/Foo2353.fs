namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2353 =
    | Foo of Foo2352
    | Bar

[<RequireQualifiedAccess>]
module Foo2353 =
    let foo: Foo2353 = Foo2353.Foo Foo2352.foo

    let tryGetFoo (foo: Foo2353) : Foo2352 option =
        match foo with
        | Foo2353.Foo foo -> Some foo
        | Foo2353.Bar -> None
