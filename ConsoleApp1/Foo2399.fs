namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2399 =
    | Foo of Foo2398
    | Bar

[<RequireQualifiedAccess>]
module Foo2399 =
    let foo: Foo2399 = Foo2399.Foo Foo2398.foo

    let tryGetFoo (foo: Foo2399) : Foo2398 option =
        match foo with
        | Foo2399.Foo foo -> Some foo
        | Foo2399.Bar -> None
