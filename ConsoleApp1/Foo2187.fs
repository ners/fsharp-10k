namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2187 =
    | Foo of Foo2186
    | Bar

[<RequireQualifiedAccess>]
module Foo2187 =
    let foo: Foo2187 = Foo2187.Foo Foo2186.foo

    let tryGetFoo (foo: Foo2187) : Foo2186 option =
        match foo with
        | Foo2187.Foo foo -> Some foo
        | Foo2187.Bar -> None
