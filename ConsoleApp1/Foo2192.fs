namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2192 =
    | Foo of Foo2191
    | Bar

[<RequireQualifiedAccess>]
module Foo2192 =
    let foo: Foo2192 = Foo2192.Foo Foo2191.foo

    let tryGetFoo (foo: Foo2192) : Foo2191 option =
        match foo with
        | Foo2192.Foo foo -> Some foo
        | Foo2192.Bar -> None
