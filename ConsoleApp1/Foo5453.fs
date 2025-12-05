namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5453 =
    | Foo of Foo5452
    | Bar

[<RequireQualifiedAccess>]
module Foo5453 =
    let foo: Foo5453 = Foo5453.Foo Foo5452.foo

    let tryGetFoo (foo: Foo5453) : Foo5452 option =
        match foo with
        | Foo5453.Foo foo -> Some foo
        | Foo5453.Bar -> None
