namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9621 =
    | Foo of Foo9620
    | Bar

[<RequireQualifiedAccess>]
module Foo9621 =
    let foo: Foo9621 = Foo9621.Foo Foo9620.foo

    let tryGetFoo (foo: Foo9621) : Foo9620 option =
        match foo with
        | Foo9621.Foo foo -> Some foo
        | Foo9621.Bar -> None
