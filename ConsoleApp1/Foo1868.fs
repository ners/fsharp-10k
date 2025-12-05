namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1868 =
    | Foo of Foo1867
    | Bar

[<RequireQualifiedAccess>]
module Foo1868 =
    let foo: Foo1868 = Foo1868.Foo Foo1867.foo

    let tryGetFoo (foo: Foo1868) : Foo1867 option =
        match foo with
        | Foo1868.Foo foo -> Some foo
        | Foo1868.Bar -> None
