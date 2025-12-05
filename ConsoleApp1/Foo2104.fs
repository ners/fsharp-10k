namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2104 =
    | Foo of Foo2103
    | Bar

[<RequireQualifiedAccess>]
module Foo2104 =
    let foo: Foo2104 = Foo2104.Foo Foo2103.foo

    let tryGetFoo (foo: Foo2104) : Foo2103 option =
        match foo with
        | Foo2104.Foo foo -> Some foo
        | Foo2104.Bar -> None
