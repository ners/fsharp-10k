namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9640 =
    | Foo of Foo9639
    | Bar

[<RequireQualifiedAccess>]
module Foo9640 =
    let foo: Foo9640 = Foo9640.Foo Foo9639.foo

    let tryGetFoo (foo: Foo9640) : Foo9639 option =
        match foo with
        | Foo9640.Foo foo -> Some foo
        | Foo9640.Bar -> None
