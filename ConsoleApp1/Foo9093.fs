namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9093 =
    | Foo of Foo9092
    | Bar

[<RequireQualifiedAccess>]
module Foo9093 =
    let foo: Foo9093 = Foo9093.Foo Foo9092.foo

    let tryGetFoo (foo: Foo9093) : Foo9092 option =
        match foo with
        | Foo9093.Foo foo -> Some foo
        | Foo9093.Bar -> None
