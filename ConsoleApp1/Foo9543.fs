namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9543 =
    | Foo of Foo9542
    | Bar

[<RequireQualifiedAccess>]
module Foo9543 =
    let foo: Foo9543 = Foo9543.Foo Foo9542.foo

    let tryGetFoo (foo: Foo9543) : Foo9542 option =
        match foo with
        | Foo9543.Foo foo -> Some foo
        | Foo9543.Bar -> None
