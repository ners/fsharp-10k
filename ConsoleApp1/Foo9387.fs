namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9387 =
    | Foo of Foo9386
    | Bar

[<RequireQualifiedAccess>]
module Foo9387 =
    let foo: Foo9387 = Foo9387.Foo Foo9386.foo

    let tryGetFoo (foo: Foo9387) : Foo9386 option =
        match foo with
        | Foo9387.Foo foo -> Some foo
        | Foo9387.Bar -> None
