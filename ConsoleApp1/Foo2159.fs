namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2159 =
    | Foo of Foo2158
    | Bar

[<RequireQualifiedAccess>]
module Foo2159 =
    let foo: Foo2159 = Foo2159.Foo Foo2158.foo

    let tryGetFoo (foo: Foo2159) : Foo2158 option =
        match foo with
        | Foo2159.Foo foo -> Some foo
        | Foo2159.Bar -> None
