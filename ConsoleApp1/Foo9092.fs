namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9092 =
    | Foo of Foo9091
    | Bar

[<RequireQualifiedAccess>]
module Foo9092 =
    let foo: Foo9092 = Foo9092.Foo Foo9091.foo

    let tryGetFoo (foo: Foo9092) : Foo9091 option =
        match foo with
        | Foo9092.Foo foo -> Some foo
        | Foo9092.Bar -> None
