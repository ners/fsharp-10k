namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9386 =
    | Foo of Foo9385
    | Bar

[<RequireQualifiedAccess>]
module Foo9386 =
    let foo: Foo9386 = Foo9386.Foo Foo9385.foo

    let tryGetFoo (foo: Foo9386) : Foo9385 option =
        match foo with
        | Foo9386.Foo foo -> Some foo
        | Foo9386.Bar -> None
