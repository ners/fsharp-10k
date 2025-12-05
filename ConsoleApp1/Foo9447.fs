namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9447 =
    | Foo of Foo9446
    | Bar

[<RequireQualifiedAccess>]
module Foo9447 =
    let foo: Foo9447 = Foo9447.Foo Foo9446.foo

    let tryGetFoo (foo: Foo9447) : Foo9446 option =
        match foo with
        | Foo9447.Foo foo -> Some foo
        | Foo9447.Bar -> None
