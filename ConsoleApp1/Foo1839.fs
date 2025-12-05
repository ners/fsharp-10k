namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1839 =
    | Foo of Foo1838
    | Bar

[<RequireQualifiedAccess>]
module Foo1839 =
    let foo: Foo1839 = Foo1839.Foo Foo1838.foo

    let tryGetFoo (foo: Foo1839) : Foo1838 option =
        match foo with
        | Foo1839.Foo foo -> Some foo
        | Foo1839.Bar -> None
