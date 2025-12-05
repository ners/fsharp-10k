namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2756 =
    | Foo of Foo2755
    | Bar

[<RequireQualifiedAccess>]
module Foo2756 =
    let foo: Foo2756 = Foo2756.Foo Foo2755.foo

    let tryGetFoo (foo: Foo2756) : Foo2755 option =
        match foo with
        | Foo2756.Foo foo -> Some foo
        | Foo2756.Bar -> None
