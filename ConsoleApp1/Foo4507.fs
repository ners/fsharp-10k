namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4507 =
    | Foo of Foo4506
    | Bar

[<RequireQualifiedAccess>]
module Foo4507 =
    let foo: Foo4507 = Foo4507.Foo Foo4506.foo

    let tryGetFoo (foo: Foo4507) : Foo4506 option =
        match foo with
        | Foo4507.Foo foo -> Some foo
        | Foo4507.Bar -> None
