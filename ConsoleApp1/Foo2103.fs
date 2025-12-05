namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2103 =
    | Foo of Foo2102
    | Bar

[<RequireQualifiedAccess>]
module Foo2103 =
    let foo: Foo2103 = Foo2103.Foo Foo2102.foo

    let tryGetFoo (foo: Foo2103) : Foo2102 option =
        match foo with
        | Foo2103.Foo foo -> Some foo
        | Foo2103.Bar -> None
