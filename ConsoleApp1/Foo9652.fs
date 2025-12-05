namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9652 =
    | Foo of Foo9651
    | Bar

[<RequireQualifiedAccess>]
module Foo9652 =
    let foo: Foo9652 = Foo9652.Foo Foo9651.foo

    let tryGetFoo (foo: Foo9652) : Foo9651 option =
        match foo with
        | Foo9652.Foo foo -> Some foo
        | Foo9652.Bar -> None
