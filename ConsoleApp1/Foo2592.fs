namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2592 =
    | Foo of Foo2591
    | Bar

[<RequireQualifiedAccess>]
module Foo2592 =
    let foo: Foo2592 = Foo2592.Foo Foo2591.foo

    let tryGetFoo (foo: Foo2592) : Foo2591 option =
        match foo with
        | Foo2592.Foo foo -> Some foo
        | Foo2592.Bar -> None
