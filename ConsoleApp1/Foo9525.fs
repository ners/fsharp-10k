namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9525 =
    | Foo of Foo9524
    | Bar

[<RequireQualifiedAccess>]
module Foo9525 =
    let foo: Foo9525 = Foo9525.Foo Foo9524.foo

    let tryGetFoo (foo: Foo9525) : Foo9524 option =
        match foo with
        | Foo9525.Foo foo -> Some foo
        | Foo9525.Bar -> None
