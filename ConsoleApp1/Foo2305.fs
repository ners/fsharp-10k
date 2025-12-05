namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2305 =
    | Foo of Foo2304
    | Bar

[<RequireQualifiedAccess>]
module Foo2305 =
    let foo: Foo2305 = Foo2305.Foo Foo2304.foo

    let tryGetFoo (foo: Foo2305) : Foo2304 option =
        match foo with
        | Foo2305.Foo foo -> Some foo
        | Foo2305.Bar -> None
