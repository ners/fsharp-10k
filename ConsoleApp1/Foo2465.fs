namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2465 =
    | Foo of Foo2464
    | Bar

[<RequireQualifiedAccess>]
module Foo2465 =
    let foo: Foo2465 = Foo2465.Foo Foo2464.foo

    let tryGetFoo (foo: Foo2465) : Foo2464 option =
        match foo with
        | Foo2465.Foo foo -> Some foo
        | Foo2465.Bar -> None
