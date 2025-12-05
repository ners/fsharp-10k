namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2433 =
    | Foo of Foo2432
    | Bar

[<RequireQualifiedAccess>]
module Foo2433 =
    let foo: Foo2433 = Foo2433.Foo Foo2432.foo

    let tryGetFoo (foo: Foo2433) : Foo2432 option =
        match foo with
        | Foo2433.Foo foo -> Some foo
        | Foo2433.Bar -> None
