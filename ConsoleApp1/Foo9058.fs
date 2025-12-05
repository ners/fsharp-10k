namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9058 =
    | Foo of Foo9057
    | Bar

[<RequireQualifiedAccess>]
module Foo9058 =
    let foo: Foo9058 = Foo9058.Foo Foo9057.foo

    let tryGetFoo (foo: Foo9058) : Foo9057 option =
        match foo with
        | Foo9058.Foo foo -> Some foo
        | Foo9058.Bar -> None
