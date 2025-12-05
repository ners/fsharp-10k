namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6344 =
    | Foo of Foo6343
    | Bar

[<RequireQualifiedAccess>]
module Foo6344 =
    let foo: Foo6344 = Foo6344.Foo Foo6343.foo

    let tryGetFoo (foo: Foo6344) : Foo6343 option =
        match foo with
        | Foo6344.Foo foo -> Some foo
        | Foo6344.Bar -> None
