namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2820 =
    | Foo of Foo2819
    | Bar

[<RequireQualifiedAccess>]
module Foo2820 =
    let foo: Foo2820 = Foo2820.Foo Foo2819.foo

    let tryGetFoo (foo: Foo2820) : Foo2819 option =
        match foo with
        | Foo2820.Foo foo -> Some foo
        | Foo2820.Bar -> None
