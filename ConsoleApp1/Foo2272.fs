namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2272 =
    | Foo of Foo2271
    | Bar

[<RequireQualifiedAccess>]
module Foo2272 =
    let foo: Foo2272 = Foo2272.Foo Foo2271.foo

    let tryGetFoo (foo: Foo2272) : Foo2271 option =
        match foo with
        | Foo2272.Foo foo -> Some foo
        | Foo2272.Bar -> None
