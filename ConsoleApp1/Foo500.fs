namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo500 =
    | Foo of Foo499
    | Bar

[<RequireQualifiedAccess>]
module Foo500 =
    let foo: Foo500 = Foo500.Foo Foo499.foo

    let tryGetFoo (foo: Foo500) : Foo499 option =
        match foo with
        | Foo500.Foo foo -> Some foo
        | Foo500.Bar -> None
