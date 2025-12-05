namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo806 =
    | Foo of Foo805
    | Bar

[<RequireQualifiedAccess>]
module Foo806 =
    let foo: Foo806 = Foo806.Foo Foo805.foo

    let tryGetFoo (foo: Foo806) : Foo805 option =
        match foo with
        | Foo806.Foo foo -> Some foo
        | Foo806.Bar -> None
