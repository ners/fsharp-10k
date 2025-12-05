namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2355 =
    | Foo of Foo2354
    | Bar

[<RequireQualifiedAccess>]
module Foo2355 =
    let foo: Foo2355 = Foo2355.Foo Foo2354.foo

    let tryGetFoo (foo: Foo2355) : Foo2354 option =
        match foo with
        | Foo2355.Foo foo -> Some foo
        | Foo2355.Bar -> None
