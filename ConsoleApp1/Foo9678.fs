namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9678 =
    | Foo of Foo9677
    | Bar

[<RequireQualifiedAccess>]
module Foo9678 =
    let foo: Foo9678 = Foo9678.Foo Foo9677.foo

    let tryGetFoo (foo: Foo9678) : Foo9677 option =
        match foo with
        | Foo9678.Foo foo -> Some foo
        | Foo9678.Bar -> None
