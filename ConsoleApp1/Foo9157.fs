namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9157 =
    | Foo of Foo9156
    | Bar

[<RequireQualifiedAccess>]
module Foo9157 =
    let foo: Foo9157 = Foo9157.Foo Foo9156.foo

    let tryGetFoo (foo: Foo9157) : Foo9156 option =
        match foo with
        | Foo9157.Foo foo -> Some foo
        | Foo9157.Bar -> None
