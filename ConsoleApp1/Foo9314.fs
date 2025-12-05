namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9314 =
    | Foo of Foo9313
    | Bar

[<RequireQualifiedAccess>]
module Foo9314 =
    let foo: Foo9314 = Foo9314.Foo Foo9313.foo

    let tryGetFoo (foo: Foo9314) : Foo9313 option =
        match foo with
        | Foo9314.Foo foo -> Some foo
        | Foo9314.Bar -> None
