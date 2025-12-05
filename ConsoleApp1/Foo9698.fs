namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9698 =
    | Foo of Foo9697
    | Bar

[<RequireQualifiedAccess>]
module Foo9698 =
    let foo: Foo9698 = Foo9698.Foo Foo9697.foo

    let tryGetFoo (foo: Foo9698) : Foo9697 option =
        match foo with
        | Foo9698.Foo foo -> Some foo
        | Foo9698.Bar -> None
