namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2153 =
    | Foo of Foo2152
    | Bar

[<RequireQualifiedAccess>]
module Foo2153 =
    let foo: Foo2153 = Foo2153.Foo Foo2152.foo

    let tryGetFoo (foo: Foo2153) : Foo2152 option =
        match foo with
        | Foo2153.Foo foo -> Some foo
        | Foo2153.Bar -> None
