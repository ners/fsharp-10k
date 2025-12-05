namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo411 =
    | Foo of Foo410
    | Bar

[<RequireQualifiedAccess>]
module Foo411 =
    let foo: Foo411 = Foo411.Foo Foo410.foo

    let tryGetFoo (foo: Foo411) : Foo410 option =
        match foo with
        | Foo411.Foo foo -> Some foo
        | Foo411.Bar -> None
