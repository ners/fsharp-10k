namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2168 =
    | Foo of Foo2167
    | Bar

[<RequireQualifiedAccess>]
module Foo2168 =
    let foo: Foo2168 = Foo2168.Foo Foo2167.foo

    let tryGetFoo (foo: Foo2168) : Foo2167 option =
        match foo with
        | Foo2168.Foo foo -> Some foo
        | Foo2168.Bar -> None
