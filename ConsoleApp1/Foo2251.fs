namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2251 =
    | Foo of Foo2250
    | Bar

[<RequireQualifiedAccess>]
module Foo2251 =
    let foo: Foo2251 = Foo2251.Foo Foo2250.foo

    let tryGetFoo (foo: Foo2251) : Foo2250 option =
        match foo with
        | Foo2251.Foo foo -> Some foo
        | Foo2251.Bar -> None
