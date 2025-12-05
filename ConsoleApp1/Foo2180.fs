namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2180 =
    | Foo of Foo2179
    | Bar

[<RequireQualifiedAccess>]
module Foo2180 =
    let foo: Foo2180 = Foo2180.Foo Foo2179.foo

    let tryGetFoo (foo: Foo2180) : Foo2179 option =
        match foo with
        | Foo2180.Foo foo -> Some foo
        | Foo2180.Bar -> None
