namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9334 =
    | Foo of Foo9333
    | Bar

[<RequireQualifiedAccess>]
module Foo9334 =
    let foo: Foo9334 = Foo9334.Foo Foo9333.foo

    let tryGetFoo (foo: Foo9334) : Foo9333 option =
        match foo with
        | Foo9334.Foo foo -> Some foo
        | Foo9334.Bar -> None
