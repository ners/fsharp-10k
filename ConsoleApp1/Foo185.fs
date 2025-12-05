namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo185 =
    | Foo of Foo184
    | Bar

[<RequireQualifiedAccess>]
module Foo185 =
    let foo: Foo185 = Foo185.Foo Foo184.foo

    let tryGetFoo (foo: Foo185) : Foo184 option =
        match foo with
        | Foo185.Foo foo -> Some foo
        | Foo185.Bar -> None
