namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo156 =
    | Foo of Foo155
    | Bar

[<RequireQualifiedAccess>]
module Foo156 =
    let foo: Foo156 = Foo156.Foo Foo155.foo

    let tryGetFoo (foo: Foo156) : Foo155 option =
        match foo with
        | Foo156.Foo foo -> Some foo
        | Foo156.Bar -> None
