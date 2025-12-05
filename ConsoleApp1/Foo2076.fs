namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2076 =
    | Foo of Foo2075
    | Bar

[<RequireQualifiedAccess>]
module Foo2076 =
    let foo: Foo2076 = Foo2076.Foo Foo2075.foo

    let tryGetFoo (foo: Foo2076) : Foo2075 option =
        match foo with
        | Foo2076.Foo foo -> Some foo
        | Foo2076.Bar -> None
