namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo112 =
    | Foo of Foo111
    | Bar

[<RequireQualifiedAccess>]
module Foo112 =
    let foo: Foo112 = Foo112.Foo Foo111.foo

    let tryGetFoo (foo: Foo112) : Foo111 option =
        match foo with
        | Foo112.Foo foo -> Some foo
        | Foo112.Bar -> None
