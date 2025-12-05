namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9521 =
    | Foo of Foo9520
    | Bar

[<RequireQualifiedAccess>]
module Foo9521 =
    let foo: Foo9521 = Foo9521.Foo Foo9520.foo

    let tryGetFoo (foo: Foo9521) : Foo9520 option =
        match foo with
        | Foo9521.Foo foo -> Some foo
        | Foo9521.Bar -> None
