namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9499 =
    | Foo of Foo9498
    | Bar

[<RequireQualifiedAccess>]
module Foo9499 =
    let foo: Foo9499 = Foo9499.Foo Foo9498.foo

    let tryGetFoo (foo: Foo9499) : Foo9498 option =
        match foo with
        | Foo9499.Foo foo -> Some foo
        | Foo9499.Bar -> None
