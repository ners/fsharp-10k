namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5356 =
    | Foo of Foo5355
    | Bar

[<RequireQualifiedAccess>]
module Foo5356 =
    let foo: Foo5356 = Foo5356.Foo Foo5355.foo

    let tryGetFoo (foo: Foo5356) : Foo5355 option =
        match foo with
        | Foo5356.Foo foo -> Some foo
        | Foo5356.Bar -> None
