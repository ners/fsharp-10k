namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1679 =
    | Foo of Foo1678
    | Bar

[<RequireQualifiedAccess>]
module Foo1679 =
    let foo: Foo1679 = Foo1679.Foo Foo1678.foo

    let tryGetFoo (foo: Foo1679) : Foo1678 option =
        match foo with
        | Foo1679.Foo foo -> Some foo
        | Foo1679.Bar -> None
