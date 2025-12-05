namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9102 =
    | Foo of Foo9101
    | Bar

[<RequireQualifiedAccess>]
module Foo9102 =
    let foo: Foo9102 = Foo9102.Foo Foo9101.foo

    let tryGetFoo (foo: Foo9102) : Foo9101 option =
        match foo with
        | Foo9102.Foo foo -> Some foo
        | Foo9102.Bar -> None
