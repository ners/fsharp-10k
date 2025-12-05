namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo551 =
    | Foo of Foo550
    | Bar

[<RequireQualifiedAccess>]
module Foo551 =
    let foo: Foo551 = Foo551.Foo Foo550.foo

    let tryGetFoo (foo: Foo551) : Foo550 option =
        match foo with
        | Foo551.Foo foo -> Some foo
        | Foo551.Bar -> None
