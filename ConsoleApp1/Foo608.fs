namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo608 =
    | Foo of Foo607
    | Bar

[<RequireQualifiedAccess>]
module Foo608 =
    let foo: Foo608 = Foo608.Foo Foo607.foo

    let tryGetFoo (foo: Foo608) : Foo607 option =
        match foo with
        | Foo608.Foo foo -> Some foo
        | Foo608.Bar -> None
