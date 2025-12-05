namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9813 =
    | Foo of Foo9812
    | Bar

[<RequireQualifiedAccess>]
module Foo9813 =
    let foo: Foo9813 = Foo9813.Foo Foo9812.foo

    let tryGetFoo (foo: Foo9813) : Foo9812 option =
        match foo with
        | Foo9813.Foo foo -> Some foo
        | Foo9813.Bar -> None
