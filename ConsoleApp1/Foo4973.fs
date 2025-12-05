namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4973 =
    | Foo of Foo4972
    | Bar

[<RequireQualifiedAccess>]
module Foo4973 =
    let foo: Foo4973 = Foo4973.Foo Foo4972.foo

    let tryGetFoo (foo: Foo4973) : Foo4972 option =
        match foo with
        | Foo4973.Foo foo -> Some foo
        | Foo4973.Bar -> None
