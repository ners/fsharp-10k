namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6507 =
    | Foo of Foo6506
    | Bar

[<RequireQualifiedAccess>]
module Foo6507 =
    let foo: Foo6507 = Foo6507.Foo Foo6506.foo

    let tryGetFoo (foo: Foo6507) : Foo6506 option =
        match foo with
        | Foo6507.Foo foo -> Some foo
        | Foo6507.Bar -> None
