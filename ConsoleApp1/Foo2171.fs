namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2171 =
    | Foo of Foo2170
    | Bar

[<RequireQualifiedAccess>]
module Foo2171 =
    let foo: Foo2171 = Foo2171.Foo Foo2170.foo

    let tryGetFoo (foo: Foo2171) : Foo2170 option =
        match foo with
        | Foo2171.Foo foo -> Some foo
        | Foo2171.Bar -> None
