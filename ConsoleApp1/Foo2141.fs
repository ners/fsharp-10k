namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2141 =
    | Foo of Foo2140
    | Bar

[<RequireQualifiedAccess>]
module Foo2141 =
    let foo: Foo2141 = Foo2141.Foo Foo2140.foo

    let tryGetFoo (foo: Foo2141) : Foo2140 option =
        match foo with
        | Foo2141.Foo foo -> Some foo
        | Foo2141.Bar -> None
