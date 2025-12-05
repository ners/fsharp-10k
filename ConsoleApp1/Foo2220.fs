namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2220 =
    | Foo of Foo2219
    | Bar

[<RequireQualifiedAccess>]
module Foo2220 =
    let foo: Foo2220 = Foo2220.Foo Foo2219.foo

    let tryGetFoo (foo: Foo2220) : Foo2219 option =
        match foo with
        | Foo2220.Foo foo -> Some foo
        | Foo2220.Bar -> None
