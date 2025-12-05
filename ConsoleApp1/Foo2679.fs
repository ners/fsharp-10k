namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2679 =
    | Foo of Foo2678
    | Bar

[<RequireQualifiedAccess>]
module Foo2679 =
    let foo: Foo2679 = Foo2679.Foo Foo2678.foo

    let tryGetFoo (foo: Foo2679) : Foo2678 option =
        match foo with
        | Foo2679.Foo foo -> Some foo
        | Foo2679.Bar -> None
