namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2357 =
    | Foo of Foo2356
    | Bar

[<RequireQualifiedAccess>]
module Foo2357 =
    let foo: Foo2357 = Foo2357.Foo Foo2356.foo

    let tryGetFoo (foo: Foo2357) : Foo2356 option =
        match foo with
        | Foo2357.Foo foo -> Some foo
        | Foo2357.Bar -> None
