namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2169 =
    | Foo of Foo2168
    | Bar

[<RequireQualifiedAccess>]
module Foo2169 =
    let foo: Foo2169 = Foo2169.Foo Foo2168.foo

    let tryGetFoo (foo: Foo2169) : Foo2168 option =
        match foo with
        | Foo2169.Foo foo -> Some foo
        | Foo2169.Bar -> None
