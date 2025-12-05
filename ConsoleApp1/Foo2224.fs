namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2224 =
    | Foo of Foo2223
    | Bar

[<RequireQualifiedAccess>]
module Foo2224 =
    let foo: Foo2224 = Foo2224.Foo Foo2223.foo

    let tryGetFoo (foo: Foo2224) : Foo2223 option =
        match foo with
        | Foo2224.Foo foo -> Some foo
        | Foo2224.Bar -> None
