namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6481 =
    | Foo of Foo6480
    | Bar

[<RequireQualifiedAccess>]
module Foo6481 =
    let foo: Foo6481 = Foo6481.Foo Foo6480.foo

    let tryGetFoo (foo: Foo6481) : Foo6480 option =
        match foo with
        | Foo6481.Foo foo -> Some foo
        | Foo6481.Bar -> None
