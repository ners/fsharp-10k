namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo241 =
    | Foo of Foo240
    | Bar

[<RequireQualifiedAccess>]
module Foo241 =
    let foo: Foo241 = Foo241.Foo Foo240.foo

    let tryGetFoo (foo: Foo241) : Foo240 option =
        match foo with
        | Foo241.Foo foo -> Some foo
        | Foo241.Bar -> None
