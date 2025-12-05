namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2356 =
    | Foo of Foo2355
    | Bar

[<RequireQualifiedAccess>]
module Foo2356 =
    let foo: Foo2356 = Foo2356.Foo Foo2355.foo

    let tryGetFoo (foo: Foo2356) : Foo2355 option =
        match foo with
        | Foo2356.Foo foo -> Some foo
        | Foo2356.Bar -> None
