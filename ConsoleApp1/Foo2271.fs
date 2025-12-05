namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2271 =
    | Foo of Foo2270
    | Bar

[<RequireQualifiedAccess>]
module Foo2271 =
    let foo: Foo2271 = Foo2271.Foo Foo2270.foo

    let tryGetFoo (foo: Foo2271) : Foo2270 option =
        match foo with
        | Foo2271.Foo foo -> Some foo
        | Foo2271.Bar -> None
