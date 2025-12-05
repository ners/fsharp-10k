namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9104 =
    | Foo of Foo9103
    | Bar

[<RequireQualifiedAccess>]
module Foo9104 =
    let foo: Foo9104 = Foo9104.Foo Foo9103.foo

    let tryGetFoo (foo: Foo9104) : Foo9103 option =
        match foo with
        | Foo9104.Foo foo -> Some foo
        | Foo9104.Bar -> None
