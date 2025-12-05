namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9737 =
    | Foo of Foo9736
    | Bar

[<RequireQualifiedAccess>]
module Foo9737 =
    let foo: Foo9737 = Foo9737.Foo Foo9736.foo

    let tryGetFoo (foo: Foo9737) : Foo9736 option =
        match foo with
        | Foo9737.Foo foo -> Some foo
        | Foo9737.Bar -> None
