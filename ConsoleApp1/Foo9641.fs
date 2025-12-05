namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9641 =
    | Foo of Foo9640
    | Bar

[<RequireQualifiedAccess>]
module Foo9641 =
    let foo: Foo9641 = Foo9641.Foo Foo9640.foo

    let tryGetFoo (foo: Foo9641) : Foo9640 option =
        match foo with
        | Foo9641.Foo foo -> Some foo
        | Foo9641.Bar -> None
