namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2194 =
    | Foo of Foo2193
    | Bar

[<RequireQualifiedAccess>]
module Foo2194 =
    let foo: Foo2194 = Foo2194.Foo Foo2193.foo

    let tryGetFoo (foo: Foo2194) : Foo2193 option =
        match foo with
        | Foo2194.Foo foo -> Some foo
        | Foo2194.Bar -> None
