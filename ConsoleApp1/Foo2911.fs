namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2911 =
    | Foo of Foo2910
    | Bar

[<RequireQualifiedAccess>]
module Foo2911 =
    let foo: Foo2911 = Foo2911.Foo Foo2910.foo

    let tryGetFoo (foo: Foo2911) : Foo2910 option =
        match foo with
        | Foo2911.Foo foo -> Some foo
        | Foo2911.Bar -> None
