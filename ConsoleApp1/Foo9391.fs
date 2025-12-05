namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9391 =
    | Foo of Foo9390
    | Bar

[<RequireQualifiedAccess>]
module Foo9391 =
    let foo: Foo9391 = Foo9391.Foo Foo9390.foo

    let tryGetFoo (foo: Foo9391) : Foo9390 option =
        match foo with
        | Foo9391.Foo foo -> Some foo
        | Foo9391.Bar -> None
