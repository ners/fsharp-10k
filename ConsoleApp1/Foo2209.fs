namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2209 =
    | Foo of Foo2208
    | Bar

[<RequireQualifiedAccess>]
module Foo2209 =
    let foo: Foo2209 = Foo2209.Foo Foo2208.foo

    let tryGetFoo (foo: Foo2209) : Foo2208 option =
        match foo with
        | Foo2209.Foo foo -> Some foo
        | Foo2209.Bar -> None
