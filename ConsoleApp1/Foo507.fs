namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo507 =
    | Foo of Foo506
    | Bar

[<RequireQualifiedAccess>]
module Foo507 =
    let foo: Foo507 = Foo507.Foo Foo506.foo

    let tryGetFoo (foo: Foo507) : Foo506 option =
        match foo with
        | Foo507.Foo foo -> Some foo
        | Foo507.Bar -> None
