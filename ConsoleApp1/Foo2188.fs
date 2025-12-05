namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2188 =
    | Foo of Foo2187
    | Bar

[<RequireQualifiedAccess>]
module Foo2188 =
    let foo: Foo2188 = Foo2188.Foo Foo2187.foo

    let tryGetFoo (foo: Foo2188) : Foo2187 option =
        match foo with
        | Foo2188.Foo foo -> Some foo
        | Foo2188.Bar -> None
