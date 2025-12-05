namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2216 =
    | Foo of Foo2215
    | Bar

[<RequireQualifiedAccess>]
module Foo2216 =
    let foo: Foo2216 = Foo2216.Foo Foo2215.foo

    let tryGetFoo (foo: Foo2216) : Foo2215 option =
        match foo with
        | Foo2216.Foo foo -> Some foo
        | Foo2216.Bar -> None
