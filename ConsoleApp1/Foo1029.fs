namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1029 =
    | Foo of Foo1028
    | Bar

[<RequireQualifiedAccess>]
module Foo1029 =
    let foo: Foo1029 = Foo1029.Foo Foo1028.foo

    let tryGetFoo (foo: Foo1029) : Foo1028 option =
        match foo with
        | Foo1029.Foo foo -> Some foo
        | Foo1029.Bar -> None
