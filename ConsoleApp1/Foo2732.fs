namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2732 =
    | Foo of Foo2731
    | Bar

[<RequireQualifiedAccess>]
module Foo2732 =
    let foo: Foo2732 = Foo2732.Foo Foo2731.foo

    let tryGetFoo (foo: Foo2732) : Foo2731 option =
        match foo with
        | Foo2732.Foo foo -> Some foo
        | Foo2732.Bar -> None
