namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo552 =
    | Foo of Foo551
    | Bar

[<RequireQualifiedAccess>]
module Foo552 =
    let foo: Foo552 = Foo552.Foo Foo551.foo

    let tryGetFoo (foo: Foo552) : Foo551 option =
        match foo with
        | Foo552.Foo foo -> Some foo
        | Foo552.Bar -> None
